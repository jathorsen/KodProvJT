# Koduppgift Jakob T

Genomgång av koduppgift.

# Hur byggs projektet och hur kör jag applikationen?
Förutsattningar för att bygga projektet är att du har Visual Studio 2022 / VSCode eller dylikt IDE som är kompatibel med C#.

Öppna projektmappen i din IDE -> Kör kommandot **dotnet build** -> **dotnet run** ELLER **dotnet watch run** för att få den att starta i webbläsare. Du kan nå endpointen via exempelvis en webbläsare eller Postman.
Notera porten som projektet körs på, i exempelbilderna är porten = 5062.

# Hur anropas Endpointen?
Endpointen nås med `https://localhost:[port]/api/data?limit={antal}`.
Exempelvis:
<img width="1159" height="635" alt="image" src="https://github.com/user-attachments/assets/9265eba8-5025-48a4-8bec-721da001ea12" />

Anropas enbart `https://localhost:[port]/api/data` eller om **limit** inte är specificerad returneras en lista med samtliga personer.

Anropas limit=0 eller om listan är returneras svar 204 No Content.
<img width="1163" height="277" alt="image" src="https://github.com/user-attachments/assets/b60e74a3-4564-4c87-b825-cb4aaaf285e0" />

Skulle **limit** vara negativt eller innehålla decimaler returneras svar 400 Bad Request.
<img width="1160" height="388" alt="image" src="https://github.com/user-attachments/assets/d79b8b6b-3638-473b-b918-cc27152be205" />

Om inläsningen av .csv filen skulle misslyckas så returneras 500 Internal Server Error. 

(I exempelbilden går det inte att läsa .csv filen då filsökvägen intentionellt är trasig).
<img width="1165" height="270" alt="image" src="https://github.com/user-attachments/assets/df218e9f-9253-4e2a-9d22-47ec2185d195" />

# Exempel på CSV formatet
CSV formatet är som följande:

**Id,Name,Age,Email**

`1,Alice,28,alice@example.com`

`2,Bea,12,bea@example.com`

`3,Ceasar,56,ceasar@example.com`

`4,David,3,david@example.com`

`osv...`
