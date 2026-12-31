# Fersha

[Türkçe](README.md) | **English**

A Windows app that brings a restaurant's tables, orders and till into one program.

[![Fersha promo video](docs/tanitim.gif)](docs/fersha-tanitim.mp4)

Click the image to watch the full video: [fersha-tanitim.mp4](docs/fersha-tanitim.mp4) (52 seconds, in Turkish).

## About the project

Fersha is my first project. Three of us built it together: Mustafa Rüştü Ferliarslan, İsmail Furkan Çağrı Şahin and me. We all had a hand in every part.

The goal was to follow a restaurant's tables, orders, reservations, till and reports from a single program instead of separately.

## What's inside

- **Tables:** Colours show which tables are free, occupied, reserved or being cleaned; an occupied table shows its bill.
- **Orders and till:** Add items to a table, take payment in cash, by card or QR, and get the change calculated.
- **Reservations:** A table can't be booked twice for overlapping times.
- **Web page:** Guests see the menu, book one of the free tables and look up their reservation by phone number.
- **Reports:** Daily sales, best sellers, waiter performance and sales by category.
- **Management:** Staff, users, tables, categories and stock. Reports and management are open to the admin and the manager only.

The interface is in Turkish.

## Screenshots

The people, orders and amounts shown are sample data. The desktop screenshots were taken with the program running under Wine on Linux, so fonts and icons may look slightly different on Windows.

| | |
| --- | --- |
| **Tables**<br>![Tables](docs/ekran/masalar.webp) | **Order**<br>![Order](docs/ekran/siparis.webp) |
| **Till**<br>![Till](docs/ekran/kasa.webp) | **Reservations**<br>![Reservations](docs/ekran/rezervasyonlar.webp) |
| **Reports**<br>![Reports](docs/ekran/raporlar.webp) | **Web reservation**<br>![Web reservation](docs/ekran/web-rezervasyon.webp) |

<details>
<summary>More screens</summary>

| | |
| --- | --- |
| **Menu management**<br>![Menu management](docs/ekran/menu.webp) | **Stock**<br>![Stock](docs/ekran/stoklar.webp) |
| **Best sellers**<br>![Best sellers](docs/ekran/cok-satanlar.webp) | **Login**<br>![Login](docs/ekran/giris.webp) |
| **Web menu**<br>![Web menu](docs/ekran/web-menu.webp) | **Reservation lookup**<br>![Reservation lookup](docs/ekran/web-sorgu.webp) |

<img src="docs/ekran/web-mobil-menu.webp" width="280" alt="Menu on a phone"> <img src="docs/ekran/web-mobil.webp" width="280" alt="Reservation on a phone">

</details>

## Built with

C#, .NET 8, Windows Forms (ReaLTaiizor), ASP.NET Core Minimal API, SQL Server, HTML, CSS, JavaScript and Bootstrap.

## Setup

You need Windows, the .NET 8 SDK and SQL Server (Express is enough).

```bash
git clone https://github.com/aliugur1/Fersha.git
cd Fersha
```

1. Open [`FERSHA.sql`](FERSHA.sql) in SQL Server Management Studio and run it. It creates the `FERSHA` database with sample data. If a database with that name already exists, it stops without touching anything; back it up and drop it first to reinstall.
2. The default server is `.\SQLEXPRESS`. For another server, put your connection string in the `FERSHA_DB` environment variable.
3. Start the program and the web page in separate terminals:

```bash
dotnet run --project FershaOtomasyon/FershaOtomasyon
dotnet run --project RestoranWebAPI/RestoranWebAPI
```

The web page opens at `http://localhost:5052/menu.html`.

### Sample logins

| User | Password | Role |
| --- | --- | --- |
| `admin` | `admin123` | Admin |
| `mudur` | `mudur123` | Manager |
| `kasiyer1` | `kasa123` | Cashier |
| `garson1` | `garson123` | Waiter |

These passwords are for trying the app only; change them for real use.

## Project layout

| Path | Contents |
| --- | --- |
| `FershaOtomasyon/` | Desktop application |
| `RestoranWebAPI/` | Web API with the menu and reservation pages |
| `FERSHA.sql` | Database schema, procedures and sample data |
| `docs/` | Promo video and screenshots |
