namespace BuscadorPolNacMostoles;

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
        ["titulo"] = "Páginas Amarillas de la Policía Nacional de Móstoles",
        ["fuente"] = "Fuentes: OpenStreetMap way 231219358 (nota v6, 2025-02-03) y webs oficiales policia.es / sede.policia.gob.es / denuncias.policia.es (consultado 2026-12-10). Comprueba siempre el dato en la fuente antes de usarlo.",
        ["resultados"] = "resultados",
        ["sinResultados"] = "Sin resultados para esa búsqueda. Prueba con menos palabras o con --listar.",
        ["prompt"] = "buscar> ",
        ["ayudaInter"] = "Escribe un término (ej: granada, extranjeria, dni, 091), 'listar', 'servicios', 'personas', 'ayuda' o 'salir'.",
        ["exportado"] = "Exportado a",
        ["cargados"] = "contactos cargados",
        ["uso"] = """
            Uso:
              BuscadorPolNacMostoles.exe [--idioma es|en|eu|ast] [--datos ruta\contactos.csv]
              BuscadorPolNacMostoles.exe --listar [--tipo servicio|persona]
              BuscadorPolNacMostoles.exe --buscar <texto...> [--tipo servicio|persona]
              BuscadorPolNacMostoles.exe --exportar <fichero.csv> [consulta...]
              BuscadorPolNacMostoles.exe --pruebas     (pruebas automáticas)
              BuscadorPolNacMostoles.exe --ayuda
            Sin argumentos arranca el modo interactivo. La búsqueda ignora
            acentos y mayúsculas: «mostoles» encuentra a «Móstoles» y
            «extranjeria» encuentra a «Extranjería».
            """,
    };

    private static readonly Dictionary<string, string> En = new()
    {
        ["titulo"] = "Yellow Pages of the National Police of Móstoles",
        ["fuente"] = "Sources: OpenStreetMap way 231219358 (note v6, 2025-02-03) and the official sites policia.es / sede.policia.gob.es / denuncias.policia.es (checked 2026-12-10). Always verify the data at the source before use.",
        ["resultados"] = "results",
        ["sinResultados"] = "No results for that search. Try fewer words or --listar.",
        ["prompt"] = "search> ",
        ["ayudaInter"] = "Type a term (e.g. granada, extranjeria, dni, 091), 'listar', 'servicios', 'personas', 'ayuda' or 'salir'.",
        ["exportado"] = "Exported to",
        ["cargados"] = "contacts loaded",
        ["uso"] = """
            Usage:
              BuscadorPolNacMostoles.exe [--idioma es|en|eu|ast] [--datos path\contactos.csv]
              BuscadorPolNacMostoles.exe --listar [--tipo servicio|persona]
              BuscadorPolNacMostoles.exe --buscar <text...> [--tipo servicio|persona]
              BuscadorPolNacMostoles.exe --exportar <file.csv> [query...]
              BuscadorPolNacMostoles.exe --pruebas     (automated tests)
              BuscadorPolNacMostoles.exe --ayuda
            With no arguments it starts interactive mode. Search ignores
            accents and case: "mostoles" finds "Móstoles" and
            "extranjeria" finds "Extranjería".
            """,
    };

    private static readonly Dictionary<string, string> Eu = new()
    {
        ["titulo"] = "Móstolesko Polizia Nazionalaren Orri Horiak",
        ["fuente"] = "Iturriak: OpenStreetMap way 231219358 (ohar v6, 2025-02-03) eta policia.es / sede.policia.gob.es / denuncias.policia.es webgune ofizialak (2026-12-10ean kontsultatuta). Erabili aurretik beti egiaztatu datua iturrian.",
        ["resultados"] = "emaitza",
        ["sinResultados"] = "Ez dago emaitzarik bilaketa horretarako. Saiatu hitz gutxiagorekin edo --listar aukerarekin.",
        ["prompt"] = "bilatu> ",
        ["ayudaInter"] = "Idatzi termino bat (adib. granada, extranjeria, dni, 091), 'listar', 'servicios', 'personas', 'ayuda' edo 'salir'.",
        ["exportado"] = "Esportatua hona",
        ["cargados"] = "kontaktu kargatuak",
        ["uso"] = """
            Erabilera:
              BuscadorPolNacMostoles.exe [--idioma es|en|eu|ast] [--datos bidea\contactos.csv]
              BuscadorPolNacMostoles.exe --listar [--tipo servicio|persona]
              BuscadorPolNacMostoles.exe --buscar <testua...> [--tipo servicio|persona]
              BuscadorPolNacMostoles.exe --exportar <fitxategia.csv> [kontsulta...]
              BuscadorPolNacMostoles.exe --pruebas     (proba automatikoak)
              BuscadorPolNacMostoles.exe --ayuda
            Argumenturik gabe modu interaktiboa irekitzen da. Bilaketak
            azentuak eta maiuskulak alde batera uzten ditu: «mostoles»
            hitzak «Móstoles» aurkitzen du.
            """,
    };

    private static readonly Dictionary<string, string> Ast = new()
    {
        ["titulo"] = "Páxines Marielles de la Policía Nacional de Móstoles",
        ["fuente"] = "Fontes: OpenStreetMap way 231219358 (nota v6, 2025-02-03) y webs oficiales policia.es / sede.policia.gob.es / denuncias.policia.es (consultáu'l 2026-12-10). Comprueba siempre'l datu na fonte enantes d'usalu.",
        ["resultados"] = "resultaos",
        ["sinResultados"] = "Ensin resultaos pa esa busqueda. Prueba con menos pallabres o con --listar.",
        ["prompt"] = "buscar> ",
        ["ayudaInter"] = "Escribi un términu (ex: granada, extranjeria, dni, 091), 'listar', 'servicios', 'personas', 'ayuda' o 'salir'.",
        ["exportado"] = "Exportáu a",
        ["cargados"] = "contactos cargaos",
        ["uso"] = """
            Usu:
              BuscadorPolNacMostoles.exe [--idioma es|en|eu|ast] [--datos ruta\contactos.csv]
              BuscadorPolNacMostoles.exe --listar [--tipo servicio|persona]
              BuscadorPolNacMostoles.exe --buscar <testu...> [--tipo servicio|persona]
              BuscadorPolNacMostoles.exe --exportar <ficheru.csv> [consulta...]
              BuscadorPolNacMostoles.exe --pruebas     (pruebes automátiques)
              BuscadorPolNacMostoles.exe --ayuda
            Ensin argumentos arranca'l mou interactivu. La busqueda
            ignora acentos y mayuscules: «mostoles» atopa a «Móstoles».
            """,
    };
}
