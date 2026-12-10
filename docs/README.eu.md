# 📒 Móstolesko Guardia Zibilaren Orri Horiak

Móstolesko (Madrid) **Guardia Zibilaren** kontaktu-datuak eta
**erreferentziazko pertsonak** bilatzeko tresna, bi bertsio baliokiderekin:

| Plataforma | Teknologia | Karpeta | Exekutagarria |
|---|---|---|---|
| 🐧 **Linux** | ☕ Java 17+ (mendekotasunik gabe) | [`linux-java/`](../linux-java/) | `buscador.jar` |
| 🪟 **Windows** | .NET 8 (C#) | [`windows-dotnet/`](../windows-dotnet/) | `BuscadorGuardiaCivilMostoles.exe` (.NET multiplataforma da: bertsio bera Linux/macOSen ere probatzen da) |

**28 kontaktu** 2026-12-10ean egiaztatuak: 20 zerbitzu/bulego eta
**karguaren arabera identifikatutako** 8 erreferentziazko pertsona
(postuaren buruzagitza, Arma Esku-hartzea, Trafiko Destakamendua,
herritarren arreta, salaketak, biktimak eta armen izapideak).

- 📍 **Kuartela (postu lurraldekoa):** Lilas kalea, 28933 Móstoles
  (iturrietan ez da tokiko telefonorik argitaratzen: erabili **062**)
- 🚗 **Trafiko Destakamendua (DESTO):** Bécquer kalea 7 atzekoa,
  28932 Móstoles — ☎ 91 614 24 08 · m-dtt-mostoles@guardiacivil.org
- 🔫 **Arma Esku-hartzea:** Lilas kalea 57, 28933 Móstoles —
  ☎ 91 613 01 02 (helbidea Móstolesko Udalaren arabera)
- ☎ **062** Guardia Zibilaren larrialdiak (24 ordu) · **900 101 062**
  doako informazio orokorra · **112** larrialdi orokorrak

> ⚠️ **Erabili aurretik beti egiaztatu datua iturrian.** 2026-12-10ean
> kontsultatutako iturriak:
> [Móstolesko Udala](https://www.mostoles.es/es/localizaciones/organismos-oficiales/cuerpos-seguridad/guardia-civil),
> [Guardia Zibilaren direktorio eta atari ofiziala](https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/)
> (DESTO Móstoles unitatea: Bécquer 7 atzekoa, 916142408) eta
> [OpenStreetMap (way 284264520)](https://www.openstreetmap.org/way/284264520),
> Lilas kaleko kuartelarentzat.
> [`datos/contactos.csv`](../datos/contactos.csv) fitxategiko lerro
> bakoitzak bere URLa darama.
>
> 👤 **Ez da inolako izen pertsonalik asmatu:** kontsultatutako iturriek
> ez dute bulego-buruen izenik argitaratzen, eta horregatik
> «erreferentziazko pertsonak» **karguaren arabera** bilatzen dira.
> Izen zehatz bat behar baduzu, eskatu Herritarren Arretan eta zuk zeuk
> gehitu ahal izango duzu CSVra (ikus gida).

> ℹ️ **Guardia Zibila** estatuko indar bat da. Ez nahastu
> **Móstolesko Udal Polizia**arekin ezta Móstolesko **Polizia
> Nazional**arekin: beste indar batzuk dira, beste telefonorekin.

## 🌍 Dokumentazioa hizkuntzaka

| Hizkuntza | README | Gida didaktikoa |
|---|---|---|
| 🇪🇸 Español | [README.es.md](README.es.md) | [guia-didactica-es.md](guia-didactica-es.md) |
| 🇬🇧 English | [README.en.md](README.en.md) | [guia-didactica-en.md](guia-didactica-en.md) |
| 🇪🇺 Euskara | **fitxategi hau** | [guia-didactica-eu.md](guia-didactica-eu.md) |
| 🟦 Asturianu / Bable | [README.ast.md](README.ast.md) | [guia-didactica-ast.md](guia-didactica-ast.md) |

Bi programen interfazea ere lau hizkuntzatan aritzen da:
`--idioma es|en|eu|ast` (datuak —izendapen eta kargu ofizialak—
gaztelaniaz geratzen dira).

## ⚡ Hasiera azkarra (30 segundo)

```bash
# Linux / Java — konpilatu eta probatu (ez du internetik ez Mavenik behar)
cd linux-java && ./compilar.sh
java -jar buscador.jar --buscar becquer
java -jar buscador.jar --listar --tipo persona
java -jar buscador.jar                  # modu interaktiboa

# Windows / .NET — PowerShell edo CMDn, windows-dotnet\ karpetan
compilar-windows.bat                     # edo: dotnet publish -c Release
publish\BuscadorGuardiaCivilMostoles.exe --buscar trafico
```

Bilaketa azentu eta maiuskulei axola gabe: `trafico` hitzak «Tráfico»
aurkitzen du eta `becquer` hitzak «Bécquer». Adibideak:
`--buscar becquer`, `--buscar armas --tipo servicio`,
`--buscar jefatura --tipo persona`, `--buscar 062`.

## ✅ Probak

```bash
./probar-todo.sh        # datuak + Java + .NET (Windowsen: windows-dotnet\ko .bat fitxategiak)
```

## 🔄 Kode ispilu (GitHub ⇄ GitLab)

Kode nagusia **GitHuben** (`BENDER35/paginas-amarillas-guardia-civil-mostoles`)
eta **GitLaben** (`BENDER_5000/paginas-amarillas-guardia-civil-mostoles`)
ispilu automatiko **bidirekzionala**:
GitHub→GitLab GitHub Actions bidez push egitean; GitLab→GitHub GitLab
CIko lanarekin eta GitHub Actionsetik 10 minuturo egiten den
azterketarekin (polling). Arkitektura, beharrezko sekretuak eta
egiaztapena: [MIRROR.md](MIRROR.md).

## 📦 Deskargatzeko prest dagoen bertsioa

`v*` etiketa bakoitzak ZIP bat argitaratzen du GitHub Releases-en,
Javaren `.jar`, Windowseko `.exe`, datuekin eta lau hizkuntzetako
dokumentazioarekin. Etiketarik gabe ere proiektua deskarga dezakezu
*Code → Download ZIP* bidez.

## 📄 Lizentzia

MIT — erabili, kopiatu eta aldatu libreki. Proiektu independente bat
da, Guardia Zibilaren ezta Móstolesko Udalaren menpekoa ez dena.
OpenStreetMap-eko tokiko datuak ODbL lizentziapean argitaratzen dira:
egiaztatu datua iturrian erabili aurretik.
