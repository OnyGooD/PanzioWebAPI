# Mészár Máté önértékelése

A projektben én foglalkoztam a Swagger beállításával valamint elkészítettem a vendégek és foglalások Controllerét, illetve DTO-it, és az értékelések DTO-it.

#### Mi sikerült
 A foglalások üzleti szabályait egy helyen, a BookingsController-ben sikerült összefogni: a létrehozás és a módosítás ugyanazt az ellenőrző metódust használja, az állapotváltásoknak pedig külön végpontjuk van (confirm, check-in, check-out, cancel). A szabálysértésekre különböző státuszkódokat használtam: az ütközés 409, a szabálysértés 422, a hibás adat 400. A Swaggerrel a csapat minden végpontot ki tudott próbálni, a hibás eseteket is.

#### Mi okozott nehézséget
 A legtöbb időt az átfedésvizsgálat vitte el. Eleinte nem volt egyértelmű, hogy a távozás napján új foglalás kezdődhet-e, és hogy a lemondott foglalásokat ki kell hagyni. Nehéz volt az állapotváltások sorrendjének átgondolása is, például hogy a lezárult foglalás nem mondható le.

#### Mit csinálnék másképp
 Sokkal jobban és érthetőebben kommunikálnánk Tomival, mivel egy kisebb félreértés végett lett ketté szedve az értékelések elkészítése, de sikerült végül egyeztetnünk.