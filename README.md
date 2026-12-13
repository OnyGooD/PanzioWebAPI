# Panzió foglalási rendszer (PanzioWebAPI)

REST API egy kisebb panzió szobáinak, vendégeinek, foglalásainak és értékeléseinek kezelésére.
ASP.NET Core Web API (.NET 10), Entity Framework Core (Code First), SQLite, .NET 10-ben.

## Indítás

**Visual Studióval:** nyissa meg a solutiont, a `PanzioWebAPI` projekt legyen az indítási projekt, majd F5 (https).

Induláskor az alkalmazás magától létrehozza a `panzio.db` SQLite-fájlt, lefuttatja a migrációkat és betölti a kezdeti adatokat. Külön adatbázis-beállítás nem szükséges.

A Swagger felület: `/swagger`

## Adatmodell ábra

Az adatmodell a megadott szerkezetet követi, saját bővítés nincs.

```mermaid
erDiagram
    RoomType ||--o{ Room : "tartalmaz"
    Room ||--o{ Booking : "foglalásai"
    Guest ||--o{ Booking : "foglal"
    Booking ||--o| Review : "értékelése"

    RoomType {
        int Id PK
        string Name UK "max 50"
        int Capacity "1-10"
        decimal PricePerNight "pozitív"
        string Description "nem kötelező"
    }
    Room {
        int Id PK
        string Number UK
        int Floor
        int RoomTypeId FK
        bool IsActive
    }
    Guest {
        int Id PK
        string Name "max 100"
        string Email UK "kis-nagybetű független"
        string Phone "nem kötelező"
        datetime RegisteredAt
    }
    Booking {
        int Id PK
        int GuestId FK
        int RoomId FK
        date CheckIn
        date CheckOut "később, mint CheckIn"
        int NumberOfGuests "legalább 1"
        string Status "5 érték"
        decimal TotalPrice "nem negatív"
        datetime CreatedAt
    }
    Review {
        int Id PK
        int BookingId FK, UK
        int Rating "1-5"
        string Comment "nem kötelező"
        datetime CreatedAt
    }
```

### Törlési viselkedés és indoklás

| Kapcsolat | Viselkedés | Indok |
|---|---|---|
| RoomType → Room | Restrict | Szobatípus nem törölhető, amíg szoba tartozik hozzá, különben a szobák típus nélkül maradnának. |
| Room → Booking | Restrict | A foglalások történeti és pénzügyi adatok. A szobát inkább inaktiválni kell (`IsActive = false`). |
| Guest → Booking | Restrict | A kimutatások a régi foglalásokra épülnek, ezért a vendég foglalásai nem tűnhetnek el. |
| Booking → Review | Cascade | Az értékelés önállóan értelmetlen, a foglalással együtt törlődik. |

Restrict esetén az API 409 Conflict választ ad érthető üzenettel.

## Üzleti szabályok

1. Egy szobára ugyanarra az időszakra nem lehet két nem lemondott foglalás. A távozás napja szabad, vagyis egy foglalás távozásának napján új foglalás kezdődhet. (409)
2. Csak aktív szoba foglalható. (422)
3. A vendégek száma nem haladhatja meg a szobatípus kapacitását. (422)
4. A foglalás teljes ára az éjszakák száma × a szobatípus éjszakánkénti ára, rögzítéskor és módosításkor számolódik, a későbbi áremelés a régi foglalásokat nem érinti.
5. Az állapot csak sorrendben változhat: függő → megerősített → bejelentkezett → kijelentkezett. Lemondani csak függő vagy megerősített foglalást lehet. (422)
6. A lemondás csak az érkezés napja előtt lehetséges. (422)
7. Értékelés csak kijelentkezett foglalásra adható (422), foglalásonként legfeljebb egy (409).

Saját szabályok:

8. Az érkezés napja nem lehet múltbeli. (422)
9. Csak függő vagy megerősített foglalás módosítható. (422)
10. Csak függő vagy lemondott foglalás törölhető, a lezárult és folyamatban lévő foglalások a kimutatások miatt megmaradnak. (422)
11. Szobatípus-név, szobaszám és vendég e-mail egyedi. (409)

## Státuszkódok

| Kód | Mikor |
|---|---|
| 200 / 201 / 204 | sikeres lekérdezés vagy módosítás / létrehozás / törlés |
| 400 | hibás kliensadat (DTO-validáció, hibás szűrő, hibás dátumsorrend) |
| 404 | nem létező erőforrás (a kérésben hivatkozott vendég, szoba, szobatípus is) |
| 409 | ütköző kérés: egyediség sérül, foglalási átfedés, kapcsolódó adat miatt nem törölhető, már van értékelés |
| 422 | üzleti szabály megsértése |

## Végpontok

| Végpont | Leírás |
|---|---|
| `GET/POST /api/RoomTypes`, `GET/PUT/DELETE /api/RoomTypes/{id}` | szobatípusok kezelése |
| `GET/POST /api/Rooms`, `GET/PUT/DELETE /api/Rooms/{id}` | szobák kezelése |
| `GET /api/Rooms/available` | szabad szobák keresése: `checkIn`, `checkOut`, `guests`, `sortBy`, `sortDirection`, `page`, `pageSize` |
| `GET/POST /api/Guests`, `GET/PUT/DELETE /api/Guests/{id}` | vendégek kezelése |
| `GET /api/Bookings` | foglalások szűrése (`from`, `to`, `status`, `guestId`), rendezése (`sortBy`, `sortDirection`), lapozása (`page`, `pageSize`), az összes találat számával |
| `POST /api/Bookings`, `GET/PUT/DELETE /api/Bookings/{id}` | foglalások kezelése |
| `POST /api/Bookings/{id}/confirm`, `/check-in`, `/check-out`, `/cancel` | állapotváltások |
| `GET/POST /api/Reviews`, `GET /api/Reviews/{id}` | értékelések rögzítése és lekérdezése |
| `GET /api/Reports/occupancy?from=&to=` | szobatípusonkénti foglaltság |
| `GET /api/Reports/revenue?from=&to=` | havi bontású bevétel |
| `GET /api/Reports/room-ratings` | szobánkénti átlagos értékelés |
| `GET /api/Reports/top-guests?count=` | legtöbbet foglaló vendégek |

Dátumformátum: `2026-12-20`. A foglalás állapota magyar, ékezetes szöveg.

A szűrés, rendezés, lapozás és az összesítések az adatbázisban futnak (`IQueryable`, `CountAsync`, `Skip/Take`, `GroupBy`).

## Tesztelés

A Swagger felületen (`/swagger`) minden végpont kipróbálható (**Try it out**). Friss adatbázissal érdemes ezeket végigpróbálni:

| Kérés | Várt kód |
|---|---|
| `POST /api/RoomTypes` meglévő névvel (`Családi`) | 409 |
| `POST /api/RoomTypes` 11-es kapacitással | 400 |
| `DELETE /api/RoomTypes/1` | 409 |
| `POST /api/Guests` meglévő e-mail más betűméretben | 409 |
| `POST /api/Bookings` szoba 7, 2027-01-06 → 2027-01-09 | 409 (átfedés) |
| `POST /api/Bookings` szoba 7, 2027-01-08 → 2027-01-10, 2 fő | 201 |
| `POST /api/Bookings` inaktív szobára (6) | 422 |
| `POST /api/Bookings` szoba 1, 2 fő | 422 (kapacitás) |
| `POST /api/Bookings/8/check-out` | 422 |
| `POST /api/Bookings/1/cancel` | 422 (lezárult) |
| `POST /api/Reviews` az 5-ös foglalásra | 201, másodszor 409 |
| `POST /api/Reviews` a 6-os foglalásra | 422 |
| `GET /api/Rooms/available?checkIn=2026-12-15&checkOut=2026-12-18&guests=5` | 200, 2 apartman |
| `GET /api/Bookings?status=megerősített` | `totalCount` 2 |
| `GET /api/Bookings?status=hibas` | 400 |
| `GET /api/Reports/revenue?from=2026-06-01&to=2026-08-01` | június 281 000, július 124 000 |

## Ismert korlátok és döntések

- Az SQLite nem kezeli natívan a `decimal` típust, ezért a pénzmezők az adatbázisban `double`-ként tárolódnak (érték-átalakítóval), így a szerver oldali összesítés és rendezés működik. Az összegek két tizedesre kerekítettek.
- A foglaltsági kimutatás szobaalapú (hány szoba foglalt az időszak valamely részén), nem éjszakaalapú.
- Az értékelés nem módosítható és nem törölhető, mert a feladat csak a rögzítést és a lekérdezést kéri.
- Nincs felhasználókezelés és jogosultság, a végpontok nyitottak.

## Források

- Microsoft Learn: ASP.NET Core és Entity Framework Core dokumentáció
- Órai anyag (Farkas videói)
- Magi Zsolti füzetvázlata
- W3Schools
- Claude
- YouTube tutorial videók