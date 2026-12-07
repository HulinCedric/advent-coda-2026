# [Chapitre 7 - Une disparition ?](https://codadvent.fr/?day=07)

Ce matin, un poste est vide.

Le lutin **Tiko** ne répond plus.
Son terminal est encore allumé.
Sa chaise est renversée.

Les registres indiquent une chose impossible : selon le système, **Tiko s'est déconnecté avant de se connecter**.

## Le temps sous influence

Depuis l’ouverture de micro-brèches avec l’`Upside Down`, les lutins ont observé un phénomène inquiétant : certaines machines semblent **désynchronisées**.

- Des événements arrivent avant leur cause
- Des actions sont datées dans le futur
- Des durées deviennent incohérentes

Les anciens parchemins parlent d’un effet bien connu de l’autre côté :

> Quand l’Upside Down s’approche,\
> l’espace se tord,\
> et le temps perd son axe ?

## Un flux d’événements instable

Le poste de Tiko était relié à un service critique : un **émetteur d’événements**, chargé d’enregistrer l’activité des lutins.

En apparence, le service fonctionne, les événements sont bien émis et tous les tests automatisés passent.

Pourtant, dans le registre de l’atelier, certaines actions semblent se dérouler dans **un ordre illogique**.
Comme si le temps hésitait, ou que quelque chose venant d’ailleurs soufflait sur les événements.

```text
[07:45:37] Luma s’est connecté
[07:45:38] Brum a réparé 1 traîneau
[07:45:38] Tiko s’est connecté
[07:45:39] Tiko a assemblé 1 train
[06:45:39] Tiko s’est déconnecté
```

Quelque chose ne colle pas.

## Ta mission

Tu dois **identifier l’anomalie temporelle** qui provoque la disparition de Tiko :

- Lire le code
- Comprendre pourquoi les événements deviennent incohérents
- Corriger ce qui doit l'être

```java
public class Workshop {
    private final List<WorkshopEvent> events = new ArrayList<>();

    public void login(String elf) {
        events.add(new LoginEvent(now(), elf));
    }

    public void logout(String elf) {
        events.add(new LogoutEvent(now(c), elf));
    }

    public void assemble(String elf, int quantity, String toy) {
        events.add(new AssemblyEvent(now(), elf, quantity, toy));
    }

    public void packageToys(String elf, int quantity, String toy) {
        events.add(new PackagingEvent(now(), elf, quantity, toy));
    }

    public void repair(String elf, String object) {
        events.add(new RepairEvent(now(), elf, object));
    }

    public List<WorkshopEvent> events() {
        return Collections.unmodifiableList(events);
    }
}
```