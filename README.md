GIK299_L2_Labbgrupp45 Labb 2 i GIK299: Disas temperaturanalys för maj. Labbgrupp 45: Jafar Hamade och Yahya Moufid
## Reflektion
 
En array har en fast storlek. Vi bestämde 31 platser när vi skapade den och sen går det inte att ändra. För maj funkar det bra, men om Disa vill lägga till dagar senare i efterhand eller kolla flera månader måste vi göra en ny, större array och kopiera över allt.

Månaderna har dessutom olika många dagar så det blir krångligt snabbt. Vi märkte det redan i labben. När vi skulle filtrera eller hitta dagar med samma temperatur fick vi först räkna hur många det blev och sen skapa en ny array med rätt storlek. Med en lista som kan växa hade vi bara kunnat lägga till saker direkt.

Vi fick också en gul varning i metoden BeraknaMedian. Eftersom antalet dagar alltid var 31 (udda) såg programmet att koden för jämnt antal, aldrig kunde köras. Det visar att koden blir låst till just maj. Vi löste det genom att använda kopia.Length i stället, då fungerar medianen även om antalet dagar ändras. Arrayen räckte för den här uppgiften. Om datan ska kunna ändra eller växa så tror vi att listan är ett bättre val. 