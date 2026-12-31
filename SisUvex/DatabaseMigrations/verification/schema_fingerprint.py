#!/usr/bin/env python3
r"""Calcula un fingerprint estable del esquema exportado por Export-Schema.sql.

Uso:
    python sql/schema/schema_fingerprint.py ruta\al\export.tsv
    python sql/schema/schema_fingerprint.py --json ruta\al\export.tsv

Algoritmo sisuvex-schema-fingerprint-v2:
- ignora la linea de metadatos (# ...) y el encabezado;
- ignora la tabla dbo.flyway_schema_history (si ya existe por un baseline);
- normaliza espacios/saltos de linea en definiciones y aplica trim a los demas campos;
- convierte cada valor a Base64 UTF-8 para evitar diferencias de escaping entre
  Python y .NET;
- ordena filas de forma determinista;
- hashea con SHA-256.

La API/Desktop deben implementar la misma canonicalizacion para verificar
que una base existente corresponde al baseline antes de marcarla.
"""

from __future__ import annotations

import argparse
import base64
import hashlib
import json
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from migration_diff import FIELDS, is_category, norm_ws, to_null  # noqa: E402

FINGERPRINT_ALGORITHM = "sisuvex-schema-fingerprint-v2"


def parse_stable_rows(path: Path) -> list[dict]:
    lines = path.read_text(encoding="utf-8-sig", newline="").splitlines()
    rows: list[dict] = []
    current = None
    header_seen = False
    for line in lines:
        if not header_seen:
            if line.startswith("categoria\t"):
                header_seen = True
            continue
        parts = line.split("\t")
        if len(parts) >= len(FIELDS) and is_category(parts[0]):
            if len(parts) > len(FIELDS):
                parts = parts[: len(FIELDS) - 1] + ["\t".join(parts[len(FIELDS) - 1:])]
            current = {key: to_null(val) for key, val in zip(FIELDS, parts)}
            rows.append(current)
        elif current is not None:
            current["definicion_objeto"] = (current.get("definicion_objeto") or "") + "\n" + line
    if not header_seen:
        raise ValueError("El archivo no tiene el encabezado TSV de Export-Schema.")
    return rows


def normalize_value(field: str, raw: str | None) -> str | None:
    if raw is None:
        return None
    if raw == "NULL":
        return None
    if field == "definicion_objeto":
        return norm_ws(raw)
    return raw.strip()


def is_history_table(row: dict) -> bool:
    return (
        row.get("categoria") == "TABLA"
        and row.get("esquema") == "dbo"
        and row.get("objeto") == "flyway_schema_history"
    )


def encode_row(row: dict) -> str:
    parts: list[str] = []
    for field in sorted(FIELDS):
        value = normalize_value(field, row.get(field))
        if value is None:
            encoded = "~"
        else:
            encoded = base64.b64encode(value.encode("utf-8")).decode("ascii")
        parts.append(f"{field}={encoded}")
    return ";".join(parts)


def fingerprint_rows(rows: list[dict]) -> tuple[str, dict]:
    counted: dict[str, int] = {}
    canonical: list[str] = []
    for raw in rows:
        if is_history_table(raw):
            continue
        category = raw.get("categoria") or ""
        counted[category] = counted.get(category, 0) + 1
        canonical.append(encode_row(raw))
    canonical.sort()
    digest = hashlib.sha256()
    digest.update((FINGERPRINT_ALGORITHM + "\n").encode("utf-8"))
    for line in canonical:
        digest.update(line.encode("utf-8"))
        digest.update(b"\n")
    return digest.hexdigest(), counted


def main() -> int:
    parser = argparse.ArgumentParser(description="Fingerprint estable de un export TSV de esquema SisUvex.")
    parser.add_argument("export", help="Archivo TSV generado por Export-Schema.ps1/sql")
    parser.add_argument("--json", action="store_true", help="Salida JSON")
    args = parser.parse_args()

    path = Path(args.export)
    if not path.exists():
        print(f"No existe: {path}", file=sys.stderr)
        return 1
    rows = parse_stable_rows(path)
    fp, counts = fingerprint_rows(rows)
    result = {
        "algorithm": FINGERPRINT_ALGORITHM,
        "sha256": fp,
        "fingerprint": f"sha256:{fp}",
        "rows": len(rows),
        "counts": dict(sorted(counts.items())),
    }
    if args.json:
        print(json.dumps(result, ensure_ascii=False, indent=2))
    else:
        print(result["fingerprint"])
        print(f"Filas: {len(rows)}")
        for key, value in sorted(counts.items()):
            print(f"  {key}: {value}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
