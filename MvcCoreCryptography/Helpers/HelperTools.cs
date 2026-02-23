namespace MvcCoreCryptography.Helpers
{
    public class HelperTools
    {
        //importante, nuestro salt debe ser exacto al tamaño de la bbdd
        public static string GenerateSalt()
        {
            Random random = new Random();
            string salt = "";
            for (int i = 1; i <= 50; ++i)
            {
                int num = random.Next(1, 255);
                char letra = Convert.ToChar(num);
                salt += letra;
            }

            return salt;
        }

        public static bool CompareArrays(byte[] a, byte[] b)
        {
            bool iguales = true;

            if (a.Length != b.Length)
            {
                iguales = false;
            }
            else
            {
                for (int i = 0; i < a.Length && iguales; ++i)
                {
                    if (!a[i].Equals(b[i]))
                    {
                        iguales = false;
                    }
                }
            }

            return iguales;
        }
    }
}
