**Pieņēmumi:**

- MAUI lietotne testēta uz Android, tīmekļa vietne uz Chrome.
- Datubāzes migrācija un testa datu pievienošana izpildās automātiski, palaižot HabitManager.WebApi projektu.
- API serveris piesaistīts 0.0.0.0.
- MAUI lietotne sasniedz API pēc <ins>datora, kurā darbojas API serveris, pašreizējās lokālās IP adreses</ins> (atjaunot pirms palaišanas).
- Tīmekļa vietne sasniedz API pēc localhost.
- Tīmekļa vietnes adrese ir localhost.

**Projekta izstrādes laikā tika izmantots:**

- **MI rīks Gemini šādām vajadzībām:**

1) Uzzināt, kā ir pieņemts nosaukt projektus .NET risinājumā.
2) Uzlabot koda kvalitāti atsevišķos failos (norādīts ar komentāriem šajos failos).
3) Uzzināt, kā strādā DTO, kāpēc tie ir vajadzīgi un kā tos implementē C#.
4) Uzzināt, kā padod JSON serializātoram divus sarakstus uzreiz, un saģenerēt atbilstošo kodu.
5) Saprast, ka JSON serializācijai vajadzīgs konstruktors, kur visu parametru tipi un nosaukumi sakrīt ar publisku īpašību tipiem un nosaukumiem klasē.
6) Uzzināt, kā viewmodeļos iegūt lietotāja ID.
7) Uzzināt, kā izveidot vienu lapu ar trīs cilnēm, un saģenerēt atbilstošo kodu.
8) Uzzināt, kā izvadīt lietotājam uznirstošo logu ar ievadi, un saģenerēt atbilstošo kodu.
9) Uzzināt, kā salidzīnāt saņemtu uznirstošajā logā datumu ar tekošu.
10) Uzzināt, kā rādīt skatam piesaistītā objekta laukus ar kādu nosacījumu vai formatēšanu (converters), un saģenerēt atbilstošo kodu.
11) Uzzināt, kā atvērt lapu virs TabBar.
12) Uzzināt, kā sarakstu no enum vērtībām attēlot checkboxos, un saģenerēt atbilstošo kodu.
13) Saprast, kādos gadījumos labāk atvērt jaunu lapu ar GoToAsync, padodot objektu vārdnicā ar QueryProperty un On...Changed.
14) Uzlabot lapas dizaina kvalitāti atsevišķos failos (norādīts ar komentāriem šajos failos).
15) Saprast, kas ir Auto un * XAMLā.
16) Uzzināt, kā paziņot UI, ka izmainījās pogas teksts.
17) Uzzināt, kur pievienot try-catch bloku, lai MAUI lietotne rādītu kļūdu paziņojumus.
18) Apdomāt, kā nosaukt API ceļus.
19) Uzzināt, ka HTTP metodē DELETE jāpadod identifikators, nevis viss objekts.
20) Uzzināt, kā atgriezt Task no sinhronās metodes.
21) Pajautāt, kur likt ToDto/ToDomain mapperus un kā tie izskatīsies.
22) Pajautāt, ko darīt ar CreateHabitDto, MarkHabitAsCompletedDto un UpdateHabitDto.
23) Uzzināt, kā sadalīt servera kļūdas pa kategorijām.
24) Pajautāt, kur ķert domēna modeļa izņēmumus un gadījumus, kad nedarbojas datu fails.
25) Uzzināt, kā pievienot ikonas TabBarā un skatā.
26) Uzzināt, kā pielikt JsonPropertyName pie record.
27) Saprast, kāpēc Android lietotne nevar piekļūt serverim.
28) Uzzināt, ka taimauts pie SocketsHttpHandler atgriež TaskCanceledException, nevis HttpRequestException.
29) Izplānot, kā pāriet no datu glabāšanas JSON uz datubāzi caur EF Core, un saģenerēt atbilstošo kodu.
30) Uzzināt, kā veikt migrācijas automātiski.
31) Saprast, ka, pārejot no JSON uz DB, vairs neder viena metode UpdateTestHabit no DataGenerator visa ieraduma pārrakstīšanai.
32) Saprast, kāpēc negrib pievienoties jauns izpildes ieraksts, ja ID ģenerējas klienta pusē, nevis datubāzē.
33) Pajautāt, ar ko TempData atšķiras no ViewBag.
34) Saģenerēt tīmekļa vietnes CSHTML lapas pēc manu MAUI skatu piemēra.
35) Uzzināt, kā veidot vietnes URL ar mazajiem burtiem.
36) Izplānot, kā ievest sinhronizāciju manā arhitektūrā, un saģenerēt atbilstošo kodu.
37) Uzzināt, kā apstrādāt atgrieztās kā JSON kļūdas no servera, un saģenerēt atbilstošo kodu.
38) Izplānot, kā ievest autorizāciju manā arhitektūrā, un saģenerēt atbilstošo kodu.
39) Uzzināt, ka pieteicoties nevajag hešot paroli pirms sūtīšanas.
40) Uzzināt, kā pievienot MAUI augšējā navigācijas joslā papildus elementus.
41) Uzzināt, kā MAUI pāradresēt lietotāju uz pieteikšanas lapu bez kļūdas parādīšanas.
42) Uzzināt, kā attēlot pieteikšanas lapu virsu pārējām lapām.

- **kursa GitHub repozitorijs "UzdevumuParvaldnieks" šādām vajadzībām:**

1) Paskatīties, kā lasīt/rakstīt failā.
2) Paskatīties, kāda ir MAUI lietotnes failu struktūra un saturs.
3) Paskatīties, kā izskatās API endpointi.
4) Paskatīties, kā izskatās API klients.
5) Paskatīties, kāda ir ASP.NET Core MVC lietotnes failu struktūra un saturs.

- **lekciju prezentācijas šādām vajadzībām:**

1) Paskatīties, kā ieslēgt Swagger.

**TO DO:**

1) Nerādīt vairākus DisplayAlert vienlaikus ar vienu un to pašu kļūdu.
2) Izveidot vietnes un programmas dizainu vienā stilā (pogu krāsas, ielādes indikatori).
3) Loģikā izmantot UTC laiku, bet attēlošanā lokālo.
4) Pabeigt sinhronizāciju.
5) Novērst situāciju, kad pieprasījumā ikviens var nolasīt paroli.