# Arkanoid

Joc tipus Arkanoid fet amb Unity 6 (URP 2D).

## Com es juga

- **Fletxa esquerra / dreta**: moure la pala.
- **Espai**: llançar la pilota (a l'inici i després de perdre una vida).
- Al menú es pot començar amb el botó **Jugar** o amb **Enter**.

L'escena inicial és `Menu` i el joc és a `Escena1`.

## Menú i millor puntuació

El menú mostra la millor puntuació (*best score*) i el botó per començar una partida.
El rècord es guarda amb `PlayerPrefs` (clau `BestScore`), així que es conserva encara que es tanqui el joc.
S'actualitza en el moment en què la puntuació de la partida el supera.

Cada partida nova comença amb 0 punts, 3 vides i el nivell 1.

## Puntuació

| Acció | Punts |
|---|---|
| Impacte a un brick resistent que no el trenca | 5 |
| Trencar un brick | 10 × resistència del brick × nivell |
| Recollir un power-up | 50 |
| Completar un nivell | 100 × nivell |

Exemple: al nivell 3, trencar un brick de 2 cops dona 10 × 2 × 3 = 60 punts.
Perdre una vida no resta punts.

## Bricks

| Color | Resistència |
|---|---|
| Vermell | 1 impacte |
| Taronja | 2 impactes |
| Gris | 3 impactes |

Quan un brick resistent rep un cop es torna més fosc i li surten esquerdes
(primer una esquerda petita i després més esquerdes).

## Pilota

- Quan comença la partida o es perd una vida, la pilota surt cap avall amb una inclinació aleatòria d'entre 10° i 25° respecte de la vertical.
- La velocitat de la pilota és sempre la mateixa (no s'accelera ni es frena amb els xocs).
- Si la pala s'està movent en el moment de l'impacte, la pilota es desvia 15° cap al costat on es mou la pala.
- En sortir de la pala, l'angle màxim és de 60° respecte de la vertical.
- La pilota mai pot anar gairebé horitzontal: sempre té com a mínim un 30% de la velocitat en vertical.

## Power-ups

Quan es trenca un brick hi ha un 15% de probabilitat que caigui un power-up (30% si el brick era resistent).
S'agafen tocant-los amb la pala. Si cauen per sota del camp desapareixen sense fer res.

| Power-up | Lletra / color | Efecte | Durada |
|---|---|---|---|
| Multibola | M / blau cel | Afegeix 2 pilotes noves que surten des d'una pilota que estigui en joc. Màxim 8 pilotes alhora. Només es perd una vida quan cau l'última pilota. | Fins que caiguin |
| Vida extra | +1 / verd | Suma una vida (màxim 9). | Instantani |
| Pala ampliada | W / groc | La pala es fa 1,5 vegades més ampla. | 10 segons |
| Pilota perforant | P / lila | Les pilotes travessen els bricks i els trenquen d'un cop sense rebotar. Continuen rebotant amb la pala i les parets. La pilota es posa de color lila. | 8 segons |

**Si s'agafa un power-up que ja està actiu**: el temps torna a començar des del principi
(no s'acumula). Per exemple, si queden 3 segons de pala ampliada i se n'agafa una altra,
torna a tenir 10 segons. La multibola sí que suma pilotes cada vegada (fins al màxim de 8).

Quan es perd una vida o s'acaba el nivell, s'acaben tots els efectes actius i desapareixen
els power-ups que estaven caient.

Probabilitat de cada tipus: multibola 30%, pala ampliada 30%, pilota perforant 25%, vida extra 15%.

## Nivells i dificultat

Quan es trenquen tots els bricks surt el panell de nivell superat i amb el botó **Next level**
es passa al següent. La puntuació i les vides es mantenen entre nivells.

A cada nivell:

- Hi ha una fila i una columna més de bricks (es comença amb 4 × 7 i el màxim és 7 × 11).
- Hi ha més bricks resistents:
  - Bricks de 2 cops: 15% al nivell 1, +8% per nivell (màxim 40%).
  - Bricks de 3 cops: 0% al nivell 1, +7% per nivell (màxim 35%).
- La pilota va una mica més ràpida (+0,5 per nivell, màxim 10).

Si s'acaba el nivell amb diverses pilotes en joc, es queda només una i les altres desapareixen.

## Final de partida

Quan es perden totes les vides surt el panell "Has perdut" i el botó **Menu** torna al menú principal,
on ja es veu el rècord actualitzat.

## Sons

Hi ha sons per: rebot a les parets, rebot a la pala, impacte en un brick resistent, brick trencat,
recollir un power-up, vida extra, perdre una vida, nivell superat, final de partida i clic als botons.
Són a `Assets/Resources/Sounds` i el volum de cadascun es pot ajustar al `SoundManager`.

## Scripts

- `GameManager`: puntuació, vides, nivells, power-ups i final de partida.
- `BricksManager`: crea els bricks de cada nivell.
- `Brick`: resistència, aspecte segons el dany i pilota perforant.
- `Ball`: llançament, rebots i velocitat de la pilota.
- `Player`: moviment de la pala i pala ampliada.
- `PowerUp`: power-up que cau i s'agafa amb la pala.
- `DeadZone`: detecta quan cau una pilota.
- `SoundManager`: reprodueix els sons.
- `MenuManager`: menú principal i millor puntuació.
