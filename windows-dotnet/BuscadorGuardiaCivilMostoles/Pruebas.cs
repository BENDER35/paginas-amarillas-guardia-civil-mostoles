namespace BuscadorGuardiaCivilMostoles;

/// <summary>
/// Pruebas automáticas sin dependencias (se ejecutan con: --pruebas).
/// Mismos casos que Pruebas.java: si algo cambia en una versión,
/// la otra lo detecta. Código de salida 1 si hay fallos.
/// </summary>
public static class Pruebas
{
    private static int _fallos;
    private static void Ok(string nombre, bool cond)
    {
        Console.WriteLine((cond ? "  OK   " : "  FALLO") + " " + nombre);
        if (!cond) _fallos++;
    }

    private static bool FuenteOk(string f) =>
        f.StartsWith("https://www.mostoles.es")
        || f.StartsWith("https://web.guardiacivil.es")
        || f.StartsWith("https://sede.guardiacivil.gob.es")
        || f.StartsWith("https://administracion.gob.es")
        || f.StartsWith("https://www.openstreetmap.org");

    public static int Ejecutar(List<Contacto> d, string? datosRuta)
    {
        _fallos = 0;
        Console.WriteLine("Contactos cargados: " + d.Count);
        Ok("carga >=24 contactos (servicios + personas)", d.Count >= 24);
        Ok("hay personas de referencia (por cargo)", d.Any(c => c.Tipo == "persona"));
        Ok("hay servicios", d.Any(c => c.Tipo == "servicio"));
        Ok("todos con id y nombre", d.All(c => !string.IsNullOrWhiteSpace(c.Id) && !string.IsNullOrWhiteSpace(c.Nombre)));
        Ok("todos con fuente verificada", d.All(c => FuenteOk(c.Fuente)));
        Ok("ninguna persona inventa un nombre propio (todas por cargo)",
            d.Where(c => c.Tipo == "persona").All(c => c.Notas.Contains("no publicado") || c.Notas.Contains("sin nombre publicado")));

        var becquer = Buscador.Buscar(d, "becquer", null);
        Ok("buscar 'becquer' encuentra el DESTO de Tráfico (S02)", becquer.Count > 0 && becquer.Any(c => c.Id == "S02"));
        Ok("'BÉCQUER' en mayúsculas y acento también encuentra", Buscador.Buscar(d, "BÉCQUER", null).Count > 0);

        var trafico = Buscador.Buscar(d, "trafico", "persona");
        Ok("'trafico' sin acento encuentra al responsable del DESTO (P03)", trafico.Count > 0 && trafico.Any(c => c.Id == "P03"));
        Ok("'tráfico' con acento también encuentra servicios", Buscador.Buscar(d, "tráfico", "servicio").Count > 0);

        Ok("buscar 'lilas' encuentra el cuartel (S01)", Buscador.Buscar(d, "lilas", null).Any(c => c.Id == "S01"));
        Ok("buscar por teléfono 916142408 (DESTO) trae >=3", Buscador.Buscar(d, "916142408", null).Count >= 3);
        Ok("buscar por teléfono 916130102 (Armas)", Buscador.Buscar(d, "916130102", null).Any(c => c.Id == "S03"));
        var armas = Buscador.Buscar(d, "armas", "servicio");
        Ok("'armas' solo servicios", armas.Count > 0 && armas.All(c => c.Tipo == "servicio"));
        var jefatura = Buscador.Buscar(d, "jefatura", "persona");
        Ok("'jefatura' encuentra P01 (solo personas)", jefatura.Count == 1 && jefatura[0].Id == "P01");
        Ok("consulta imposible -> lista vacía (no excepción)", Buscador.Buscar(d, "xyzzy-inexistente-123", null).Count == 0);
        var dos = Buscador.Buscar(d, "intervencion armas", null);
        Ok("búsqueda con dos términos (AND)", dos.Count > 0 && dos.All(c =>
            Buscador.Normalizar(c.Haystack()).Contains("intervencion")
            && Buscador.Normalizar(c.Haystack()).Contains("armas")));

        string[] extra = datosRuta != null ? new[] { "--datos", datosRuta } : Array.Empty<string>();
        int Salir(string[] a) => Program.Ejecutar(a.Concat(extra).ToArray());
        Ok("Main --buscar becquer sale 0", Salir(new[] { "--buscar", "becquer" }) == 0);
        Ok("Main sin resultados sale 2", Salir(new[] { "--buscar", "xyzzy-inexistente-123" }) == 2);
        Ok("Main --ayuda sale 0", Salir(new[] { "--ayuda" }) == 0);
        Ok("Main --listar --tipo persona sale 0", Salir(new[] { "--listar", "--tipo", "persona" }) == 0);
        Ok("Main --idioma en --buscar sale 0", Salir(new[] { "--buscar", "becquer", "--idioma", "en" }) == 0);
        Ok("Main --idioma eu --buscar sale 0", Salir(new[] { "--buscar", "becquer", "--idioma", "eu" }) == 0);
        Ok("Main --idioma ast --buscar sale 0", Salir(new[] { "--buscar", "becquer", "--idioma", "ast" }) == 0);
        Ok("Main --exportar crea el fichero", Salir(new[] { "--exportar", "prueba-export.csv", "--buscar", "trafico" }) == 0
                && File.ReadAllLines("prueba-export.csv").Length >= 2);
        try { File.Delete("prueba-export.csv"); } catch { /* sin importancia */ }
        Ok("Main opción desconocida sale 1", Salir(new[] { "--opcion-rara" }) == 1);

        Console.WriteLine(_fallos == 0 ? "\nTODAS LAS PRUEBAS PASAN ✅" : "\nFALLOS: " + _fallos + " ❌");
        return _fallos == 0 ? 0 : 1;
    }
}
