## Molnár Tomi Önértékelése

Nálam volt a projekt alapjainak elkészítése, a szobatípusok és a szobák kezelése, az értékelések egy része és a kimutatások.

##### Mi sikerült:
Az adatbázis a megadott szerkezet szerint, migrációkkal jön létre, a megszorítások (egyediség, CHECK feltételek) az adatbázisban is érvényesülnek. Az alkalmazás induláskor magától lefuttatja a migrációkat és betölti a kezdeti adatokat, így az értékelőnek nem kell semmit külön beállítania. A kimutatások (foglaltság, havi bevétel, szobánkénti átlagos értékelés, legtöbbet foglaló vendégek) az adatbázisban számolnak, nem a memóriában. A szabad szobák keresése is az én részem volt, ez a lekérdezések közül a legösszetettebb.

##### Mi okozott nehézséget:
Az SQLite nem kezeli jól a decimal típust, ezért a pénzmezőket double-ként kellett tárolni, különben az összesítések hibát dobtak. A GroupBy lekérdezéseknél többször előfordult, hogy az EF Core nem tudta SQL-re fordítani a kifejezést, ezért át kellett írnom őket. A foglaltsági kimutatást is egyszerűsítenem kellett: szobaalapú lett, mert az éjszakák szerinti számítás SQLite-on nem fordítható le.

##### Mit csinálnék másképp:
A foglaltságot éjszakák szerint is megmutatnám. A seed adatokat tudatosabban tervezném meg előre, mert a kimutatások próbáihoz sokszor kellett módosítani őket. Végül a lekérdezéseket és a kimutatásokat is teszteléssel fedném le.

![like emoji](https://i.pinimg.com/474x/9f/a0/01/9fa00143f4b882f7ebf803e5e7723629.jpg)