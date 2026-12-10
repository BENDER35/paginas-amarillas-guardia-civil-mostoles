# 📒 Páginas Amarillas de la Guardia Civil de Móstoles

Buscador de **datos de contacto** y **personas de referencia** de la
Guardia Civil de Móstoles (Madrid), con dos versiones equivalentes:

| Plataforma | Tecnología | Carpeta | Ejecutable |
|---|---|---|---|
| 🐧 **Linux** | ☕ Java 17+ (sin dependencias) | [`linux-java/`](../linux-java/) | `buscador.jar` |
| 🪟 **Windows** | .NET 8 (C#) | [`windows-dotnet/`](../windows-dotnet/) | `BuscadorGuardiaCivilMostoles.exe` (.NET es multiplataforma: la misma versión se prueba también en Linux/macOS) |

**28 contactos** consultados el **2026-12-10**: 20 servicios y 8 personas
de referencia **por cargo** (jefatura, Intervención de Armas, DESTO de
Tráfico, atención a la ciudadanía, denuncias, víctimas y armas).

- 📍 **Cuartel:** Calle de las Lilas, 28933 Móstoles (sin teléfono local
  publicado en las fuentes consultadas: usa el **062**, 24 horas)
- 🚗 **DESTO de Tráfico:** C/ Bécquer 7 posterior, 28932 — ☎ 916142408
- 🔫 **Intervención de Armas:** C/ Lilas 57, 28933 — ☎ 916130102
- ☎ **900 101 062** información general gratuita

> ⚠️ Verifica cada dato en su fuente (columna `fuente` del CSV):
> [Ayuntamiento de Móstoles](https://www.mostoles.es/es/localizaciones/organismos-oficiales/cuerpos-seguridad/guardia-civil),
> [directorio y portal oficiales de la Guardia Civil](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/)
> y [OpenStreetMap (way 284264520)](https://www.openstreetmap.org/way/284264520).
> 👤 Sin nombres personales inventados: las «personas de referencia» se
> identifican **por su cargo**, porque las fuentes no publican nombres.
>
> ℹ️ La Guardia Civil no es la Policía Municipal de Móstoles ni la
> Policía Nacional: son cuerpos distintos.

## 🌍 Idiomas

| Idioma | README | Guía didáctica |
|---|---|---|
| 🇪🇸 Español | **este fichero** | [guia-didactica-es.md](guia-didactica-es.md) |
| 🇬🇧 English | [README.en.md](README.en.md) | [guia-didactica-en.md](guia-didactica-en.md) |
| 🇪🇺 Euskara | [README.eu.md](README.eu.md) | [guia-didactica-eu.md](guia-didactica-eu.md) |
| 🟦 Asturianu / Bable | [README.ast.md](README.ast.md) | [guia-didactica-ast.md](guia-didactica-ast.md) |

La interfaz también habla los cuatro idiomas: `--idioma es|en|eu|ast`.

## ⚡ Uso rápido

```bash
cd linux-java && ./compilar.sh
java -jar buscador.jar --buscar becquer
java -jar buscador.jar --listar --tipo persona
java -jar buscador.jar            # modo interactivo

# Windows / .NET (en windows-dotnet\)
compilar-windows.bat
publish\BuscadorGuardiaCivilMostoles.exe --buscar trafico
```

La búsqueda ignora acentos y mayúsculas: `trafico` encuentra «Tráfico».

## ✅ Pruebas · 🔄 Espejo · 📦 Release

```bash
./probar-todo.sh
```

GitHub ⇄ GitLab bidireccional: ver [MIRROR.md](MIRROR.md). Cada etiqueta
`v*` publica un ZIP en GitHub Releases con jar, exe, datos y docs.

## 📄 Licencia

MIT. Proyecto independiente, sin afiliación con la Guardia Civil ni con
el Ayuntamiento de Móstoles. Datos de OpenStreetMap bajo licencia ODbL.
El README principal del proyecto está en la raíz del repositorio.
