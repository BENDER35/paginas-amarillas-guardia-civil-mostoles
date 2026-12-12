# 📒 Páginas Amarillas de la Guardia Civil de Móstoles

Buscador de **datos de contacto** y **personas de referencia** de la
Guardia Civil de Móstoles (Madrid), con dos versiones equivalentes:

| Plataforma | Tecnología | Carpeta | Ejecutable |
|---|---|---|---|
| 🐧 **Linux** | ☕ Java 17+ (sin dependencias) | [`linux-java/`](linux-java/) | `buscador.jar` |
| 🪟 **Windows** | .NET 8 (C#) | [`windows-dotnet/`](windows-dotnet/) | `BuscadorGuardiaCivilMostoles.exe` (.NET es multiplataforma: la misma versión se prueba también en Linux/macOS) |

**28 contactos** consultados el **2026-12-10**: 20 servicios/oficinas y
8 personas de referencia **identificadas por su cargo** (jefatura del
puesto, Intervención de Armas, Destacamento de Tráfico, atención a la
ciudadanía, denuncias, víctimas y trámites de armas).

- 📍 **Cuartel (puesto territorial):** Calle de las Lilas, 28933 Móstoles
  (sin teléfono local publicado en las fuentes consultadas: usa el **062**)
- 🚗 **Destacamento de Tráfico (DESTO):** C/ Bécquer 7 posterior,
  28932 Móstoles — ☎ 91 614 24 08 · m-dtt-mostoles@guardiacivil.org
- 🔫 **Intervención de Armas:** C/ Lilas 57, 28933 Móstoles — ☎ 91 613 01 02
  (dirección según el Ayuntamiento de Móstoles)
- ☎ **062** emergencias de la Guardia Civil (24 h) · **900 101 062**
  información general gratuita · **112** emergencias generales

> ⚠️ **Verifica siempre el dato en la fuente antes de usarlo.** Fuentes
> consultadas el 2026-12-10: el
> [Ayuntamiento de Móstoles](https://www.mostoles.es/es/localizaciones/organismos-oficiales/cuerpos-seguridad/guardia-civil),
> el [directorio oficial y el portal de la Guardia Civil](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/)
> (unidad DESTO Móstoles: Bécquer 7 posterior, 916 14 24 08) y
> [OpenStreetMap (way 284264520)](https://www.openstreetmap.org/way/284264520)
> para el cuartel de la Calle de las Lilas.
> Cada fila de [`datos/contactos.csv`](datos/contactos.csv) lleva su URL.
>
> 👤 **Sin nombres personales inventados:** las fuentes consultadas no
> publican el nombre de los responsables de cada oficina, así que las
> «personas de referencia» se buscan **por cargo**. Si necesitas un
> nombre concreto, pídelo en Atención a la Ciudadanía y podrás añadirlo
> tú mismo al CSV (ver la guía).

> ℹ️ La **Guardia Civil** es un cuerpo estatal. No la confundas con la
> **Policía Municipal/Local de Móstoles** ni con la **Policía Nacional**
> de Móstoles: son cuerpos distintos, con otros teléfonos.

## 🌍 Documentación por idioma / Documentation by language

| Idioma | README | Guía didáctica |
|---|---|---|
| 🇪🇸 Español | [docs/README.es.md](docs/README.es.md) | [docs/guia-didactica-es.md](docs/guia-didactica-es.md) |
| 🇬🇧 English | [docs/README.en.md](docs/README.en.md) | [docs/guia-didactica-en.md](docs/guia-didactica-en.md) |
| 🇪🇺 Euskara | [docs/README.eu.md](docs/README.eu.md) | [docs/guia-didactica-eu.md](docs/guia-didactica-eu.md) |
| 🟦 Asturianu / Bable | [docs/README.ast.md](docs/README.ast.md) | [docs/guia-didactica-ast.md](docs/guia-didactica-ast.md) |

La interfaz de ambos programas también habla los cuatro idiomas:
`--idioma es|en|eu|ast` (los datos —denominaciones y cargos oficiales—
quedan en castellano).

## ⚡ Uso rápido (30 segundos)

```bash
# Linux / Java — compilar y probar (no necesita internet ni Maven)
cd linux-java && ./compilar.sh
java -jar buscador.jar --buscar becquer
java -jar buscador.jar --listar --tipo persona
java -jar buscador.jar                  # modo interactivo

# Windows / .NET — en PowerShell o CMD, dentro de windows-dotnet\
compilar-windows.bat                     # o: dotnet publish -c Release
publish\BuscadorGuardiaCivilMostoles.exe --buscar trafico
```

Búsqueda sin acentos ni mayúsculas: `mostoles`, `MOSTOLES` y `Móstoles`
encuentran lo mismo; `trafico` encuentra «Tráfico» y `becquer` encuentra
«Bécquer». Ejemplos: `--buscar becquer`, `--buscar armas --tipo servicio`,
`--buscar jefatura --tipo persona`, `--buscar 062`.

## ✅ Pruebas

```bash
./probar-todo.sh        # datos + Java + .NET (en Windows: los .bat de windows-dotnet\)
```

## 🔄 Código espejo (GitHub ⇄ GitLab)

Repositorio principal en **GitHub** (`BENDER35/paginas-amarillas-guardia-civil-mostoles`)
y espejo automático **bidireccional** en **GitLab**
(`BENDER_5000/paginas-amarillas-guardia-civil-mostoles`):
GitHub→GitLab por GitHub Actions al empujar; GitLab→GitHub por el
trabajo de GitLab CI más un sondeo cada 10 minutos desde GitHub Actions.
Arquitectura, secretos y verificación: [docs/MIRROR.md](docs/MIRROR.md).

## 📦 Versión lista para descargar

Cada etiqueta `v*` publica un ZIP en GitHub Releases con el `.jar` de Java,
el `.exe` de Windows, los datos y la documentación en los cuatro idiomas.
Sin etiqueta también puedes descargar el proyecto con *Code → Download ZIP*.

## 📄 Licencia

MIT — úsalo, cópialo y modifícalo libremente. Este proyecto es
independiente y no está afiliado a la Guardia Civil ni al Ayuntamiento
de Móstoles. Los datos locales de OpenStreetMap se publican bajo licencia
ODbL: verifica el dato en la fuente antes de usarlo.

<!-- PLATAFORMAS:INICIO -->
## Plataformas: Windows · Android (APK) · Termux y espejo GitHub <-> GitLab

| Plataforma | Versión en este repo | Uso |
|---|---|---|
| Linux | Programa principal del repo (`probar-todo.sh`) | Ejecuta el programa como indica el README principal |
| Windows | `windows/paginas-amarillas-guardia-civil-mostoles.cmd` / `windows/paginas-amarillas-guardia-civil-mostoles.ps1`, o el proyecto .NET: `windows-dotnet/BuscadorGuardiaCivilMostoles/BuscadorGuardiaCivilMostoles.csproj` | `powershell -ExecutionPolicy Bypass -File windows\paginas-amarillas-guardia-civil-mostoles.ps1 --list` · `windows\paginas-amarillas-guardia-civil-mostoles.cmd` |
| Android (APK) | `android/paginas-amarillas-guardia-civil-mostoles.apk` (WebView + puente a Termux) | Instala el APK y pulsa «Ejecutar en Termux» (requiere Termux de F-Droid) |
| Termux | `termux/paginas-amarillas-guardia-civil-mostoles.sh` | `bash termux/paginas-amarillas-guardia-civil-mostoles.sh --install` · `bash termux/paginas-amarillas-guardia-civil-mostoles.sh --list` · `bash termux/paginas-amarillas-guardia-civil-mostoles.sh --run 1` |

- **Espejo bidireccional automático:** GitHub: https://github.com/BENDER35/paginas-amarillas-guardia-civil-mostoles · GitLab: https://gitlab.com/BENDER_5000/paginas-amarillas-guardia-civil-mostoles
- GitLab → GitHub: *push mirror* nativo de GitLab (Settings → Repository → Mirroring) + respaldo `mirror-pull-gitlab.yml`.
- GitHub → GitLab: workflow `mirror-to-gitlab.yml` + `scripts/mirror.sh --to gitlab` (sin `--force`; si diverge, avisa).
- Verificar sin escribir: `bash scripts/mirror.sh --to gitlab --verify` y `bash scripts/mirror.sh --to github --verify`.
- Detalle completo y comandos de compilación: [`PLATAFORMAS.md`](PLATAFORMAS.md).
<!-- PLATAFORMAS:FIN -->
