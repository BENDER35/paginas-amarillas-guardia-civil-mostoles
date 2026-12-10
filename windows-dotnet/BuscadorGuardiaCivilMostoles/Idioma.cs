namespace BuscadorGuardiaCivilMostoles;

/// <summary>
/// Textos de la interfaz en español, inglés, euskera y asturiano (bable).
/// Los datos (denominaciones oficiales y cargos) permanecen en castellano.
/// Misma tabla que Idioma.java: las dos versiones se comportan igual.
/// </summary>
public sealed class Idioma
{
    private readonly Dictionary<string, string> _t;
    public string Codigo { get; }
    private Idioma(string codigo, Dictionary<string, string> t) { Codigo = codigo; _t = t; }
    public string Get(string clave) => _t.TryGetValue(clave, out var v) ? v : clave;

    public static Idioma De(string? codigo) => codigo?.ToLowerInvariant() switch
    {
        "en" or "english" => new Idioma("en", En),
        "eu" or "euskera" or "basque" => new Idioma("eu", Eu),
        "ast" or "bable" or "asturiano" or "asturian" => new Idioma("ast", Ast),
        _ => new Idioma("es", Es),
    };

    private static readonly Dictionary<string, string> Es = new()
    {
        ["titulo"] = "Páginas Amarillas de la Guardia Civil de Móstoles",
        ["fuente"] = "Fuentes: Ayuntamiento de Móstoles (mostoles.es), directorio oficial y portal de la Guardia Civil (web.guardiacivil.es / sede.guardiacivil.gob.es) y OpenStreetMap way 284264520 (consultado 2026-12-10). Comprueba siempre el dato en la fuente antes de usarlo.",
        ["resultados"] = "resultados",
        ["sinResultados"] = "Sin resultados para esa búsqueda. Prueba con menos palabras o con --listar.",
        ["prompt"] = "buscar> ",
        ["ayudaInter"] = "Escribe un término (ej: becquer, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' o 'salir'.",
        ["exportado"] = "Exportado a",
        ["cargados"] = "contactos cargados",
        ["uso"] = """
            Uso:
              BuscadorGuardiaCivilMostoles.exe [--idioma es|en|eu|ast] [--datos ruta\contactos.csv]
              BuscadorGuardiaCivilMostoles.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilMostoles.exe --buscar <texto...> [--tipo servicio|persona]
              BuscadorGuardiaCivilMostoles.exe --exportar <fichero.csv> [consulta...]
              BuscadorGuardiaCivilMostoles.exe --pruebas     (pruebas automáticas)
              BuscadorGuardiaCivilMostoles.exe --ayuda
            Sin argumentos arranca el modo interactivo. La búsqueda ignora
            acentos y mayúsculas: «mostoles» encuentra a «Móstoles» y
            «trafico» encuentra a «Tráfico».
            """,
    };

    private static readonly Dictionary<string, string> En = new()
    {
        ["titulo"] = "Yellow Pages of the Guardia Civil of Móstoles",
        ["fuente"] = "Sources: Móstoles Town Council (mostoles.es), the official Guardia Civil directory and portal (web.guardiacivil.es / sede.guardiacivil.gob.es) and OpenStreetMap way 284264520 (checked 2026-12-10). Always verify the data at the source before use.",
        ["resultados"] = "results",
        ["sinResultados"] = "No results for that search. Try fewer words or --listar.",
        ["prompt"] = "search> ",
        ["ayudaInter"] = "Type a term (e.g. becquer, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' or 'salir'.",
        ["exportado"] = "Exported to",
        ["cargados"] = "contacts loaded",
        ["uso"] = """
            Usage:
              BuscadorGuardiaCivilMostoles.exe [--idioma es|en|eu|ast] [--datos path\contactos.csv]
              BuscadorGuardiaCivilMostoles.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilMostoles.exe --buscar <text...> [--tipo servicio|persona]
              BuscadorGuardiaCivilMostoles.exe --exportar <file.csv> [query...]
              BuscadorGuardiaCivilMostoles.exe --pruebas     (automated tests)
              BuscadorGuardiaCivilMostoles.exe --ayuda
            With no arguments it starts interactive mode. Search ignores
            accents and case: "mostoles" finds "Móstoles" and
            "trafico" finds "Tráfico".
            """,
    };

    private static readonly Dictionary<string, string> Eu = new()
    {
        ["titulo"] = "Móstolesko Guardia Zibilaren Orri Horiak",
        ["fuente"] = "Iturriak: Móstolesko Udala (mostoles.es), Guardia Zibilaren direktorio eta atari ofizialak (web.guardiacivil.es / sede.guardiacivil.gob.es) eta OpenStreetMap way 284264520 (2026-12-10ean kontsultatuta). Erabili aurretik beti egiaztatu datua iturrian.",
        ["resultados"] = "emaitza",
        ["sinResultados"] = "Ez dago emaitzarik bilaketa horretarako. Saiatu hitz gutxiagorekin edo --listar aukerarekin.",
        ["prompt"] = "bilatu> ",
        ["ayudaInter"] = "Idatzi termino bat (adib. becquer, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' edo 'salir'.",
        ["exportado"] = "Esportatua hona",
        ["cargados"] = "kontaktu kargatuak",
        ["uso"] = """
            Erabilera:
              BuscadorGuardiaCivilMostoles.exe [--idioma es|en|eu|ast] [--datos bidea\contactos.csv]
              BuscadorGuardiaCivilMostoles.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilMostoles.exe --buscar <testua...> [--tipo servicio|persona]
              BuscadorGuardiaCivilMostoles.exe --exportar <fitxategia.csv> [kontsulta...]
              BuscadorGuardiaCivilMostoles.exe --pruebas     (proba automatikoak)
              BuscadorGuardiaCivilMostoles.exe --ayuda
            Argumenturik gabe modu interaktiboa irekitzen da. Bilaketak
            azentuak eta maiuskulak alde batera uzten ditu: «mostoles»
            hitzak «Móstoles» aurkitzen du.
            """,
    };

    private static readonly Dictionary<string, string> Ast = new()
    {
        ["titulo"] = "Páxines Marielles de la Guardia Civil de Móstoles",
        ["fuente"] = "Fontes: Conceyu de Móstoles (mostoles.es), direutoriu y portal oficiales de la Guardia Civil (web.guardiacivil.es / sede.guardiacivil.gob.es) y OpenStreetMap way 284264520 (consultáu'l 2026-12-10). Comprueba siempre'l datu na fonte enantes d'usalu.",
        ["resultados"] = "resultaos",
        ["sinResultados"] = "Ensin resultaos pa esa busqueda. Prueba con menos pallabres o con --listar.",
        ["prompt"] = "buscar> ",
        ["ayudaInter"] = "Escribi un términu (ex: becquer, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' o 'salir'.",
        ["exportado"] = "Exportáu a",
        ["cargados"] = "contactos cargaos",
        ["uso"] = """
            Usu:
              BuscadorGuardiaCivilMostoles.exe [--idioma es|en|eu|ast] [--datos ruta\contactos.csv]
              BuscadorGuardiaCivilMostoles.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilMostoles.exe --buscar <testu...> [--tipo servicio|persona]
              BuscadorGuardiaCivilMostoles.exe --exportar <ficheru.csv> [consulta...]
              BuscadorGuardiaCivilMostoles.exe --pruebas     (pruebes automátiques)
              BuscadorGuardiaCivilMostoles.exe --ayuda
            Ensin argumentos arranca'l mou interactivu. La busqueda
            ignora acentos y mayuscules: «mostoles» atopa a «Móstoles».
            """,
    };
}
