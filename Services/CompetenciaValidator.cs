namespace PotyRetiradasApi.Services;

/// <summary>
/// AnoMes representa uma competência (AAAAMM), não uma data.
/// 01 a 12 são meses regulares e 13 é o Extra anual.
/// </summary>
internal static class CompetenciaValidator
{
    private const int MesMaximo = 13;

    public static void Validar(string anoMes)
    {
        if (anoMes.Length != 6)
        {
            throw new ArgumentException("O ano/mês deve estar no formato yyyyMM.");
        }

        if (!int.TryParse(anoMes[..4], out var ano) ||
            !anoMes[..4].All(char.IsAsciiDigit))
        {
            throw new ArgumentException("O ano do campo AnoMes é inválido.");
        }

        if (!int.TryParse(anoMes[4..], out var mes) ||
            !anoMes[4..].All(char.IsAsciiDigit))
        {
            throw new ArgumentException("O mês do campo AnoMes é inválido.");
        }

        if (ano < 2000 || ano > 2100)
        {
            throw new ArgumentException("O ano do campo AnoMes deve estar entre 2000 e 2100.");
        }

        if (mes < 1 || mes > MesMaximo)
        {
            throw new ArgumentException("O mês do campo AnoMes deve estar entre 01 e 13.");
        }
    }

    // Preserva a faixa histórica de anos do endpoint de colaboradores pendentes.
    public static void ValidarFormatoConsulta(string anoMes)
    {
        const string mensagemInvalida =
            "O campo anoMes deve estar no formato AAAAMM e conter um mês válido.";

        if (anoMes.Length != 6 || !anoMes.All(char.IsAsciiDigit) ||
            !int.TryParse(anoMes[..4], out var ano) || ano < 1900 || ano > 2200 ||
            !int.TryParse(anoMes[4..], out var mes) || mes < 1 || mes > MesMaximo)
        {
            throw new ArgumentException(mensagemInvalida);
        }
    }
}
