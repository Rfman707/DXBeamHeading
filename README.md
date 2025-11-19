This is my first Real attempt at publishing some code or a working project. This is a Visual studio 2022 (VB) program used to send a beam heading via a com port to your controller (ESP32/Atduino)
The program lets you Search for the Other Stations Call Prefix e.g. F6ARC, and selecting a suitable Row from the Listview box, sends the shortPath direction once a Comport has been selected and tested.
This serial information is used to control your rotator's direction via your home made, modified or comercial rotator controller. I used a web based controller to control an old EMOTATOR 105.
The code was developed on the free version of Visual Studio 2022 and SQL Server EXPRESS 2022. 
I am based in Adelaide, South Australia, so the headings are based on my QTH (PF95fe), my Call is VK5CT
The Short Path Directions can be altered, by altering the SQl servers database 'DXCC, table DXccAu, column, ShortPath .. headings, based on your own location. I used a text file generated from this website http://ok2pbq.atesystem.cz/prog/dxcclist.php
There is a DXCC.bak file, that is required for the Database to be Restored into your instance of SQLEXPRESS on your PC.
This contains the database, tables and Stored Procedures.
