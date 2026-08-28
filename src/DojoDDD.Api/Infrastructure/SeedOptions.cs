namespace DojoDDD.Api.Infrastructure
{
    public class SeedOptions
    {
        public const string SectionName = "Seed";

        public string Locale { get; set; } = "pt_BR";
        public int RandomSeed { get; set; } = 42;
        public int Clientes { get; set; } = 10;
        public int Produtos { get; set; } = 5;
        public bool SkipSeed { get; set; }

        public static SeedOptions Default => new SeedOptions();

        public static SeedOptions Vazio => new SeedOptions { SkipSeed = true, Clientes = 0, Produtos = 0 };
    }
}
