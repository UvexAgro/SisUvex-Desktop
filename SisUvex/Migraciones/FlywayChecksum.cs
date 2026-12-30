using System.Text;

namespace SisUvex.Migraciones
{
    /// <summary>
    /// Checksum de Flyway: CRC32 de los bytes UTF-8 de cada línea, sin saltos de línea ni BOM, como entero con signo.
    /// Copia de FlywayChecksum de SisUvex-Api: los dos deben dar siempre el mismo valor.
    /// </summary>
    public static class FlywayChecksum
    {
        private static readonly uint[] Table = BuildTable();

        public static int Compute(string filePath)
        {
            using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var reader = new StreamReader(stream, new UTF8Encoding(false, true), detectEncodingFromByteOrderMarks: true);

            uint crc = 0xFFFFFFFFu;
            bool first = true;
            string? line;
            while ((line = reader.ReadLine()) is not null)
            {
                if (first && line.Length > 0 && line[0] == '\uFEFF')
                    line = line[1..];
                first = false;

                foreach (byte b in Encoding.UTF8.GetBytes(line))
                    crc = Table[(crc ^ b) & 0xFF] ^ (crc >> 8);
            }

            return unchecked((int)(crc ^ 0xFFFFFFFFu));
        }

        private static uint[] BuildTable()
        {
            var table = new uint[256];
            for (uint i = 0; i < table.Length; i++)
            {
                uint value = i;
                for (int bit = 0; bit < 8; bit++)
                    value = (value & 1) != 0 ? 0xEDB88320u ^ (value >> 1) : value >> 1;
                table[i] = value;
            }
            return table;
        }
    }
}