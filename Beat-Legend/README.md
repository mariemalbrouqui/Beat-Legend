# Beat-Legend

Beat-Legend est une application mobile Android développée en .NET MAUI
(C#, XAML). Elle permet de consulter un catalogue de cartes, gérer sa
collection, mettre des cartes en vente dans la boutique et recevoir
des notifications locales.

## Prérequis d'installation

- Windows 10/11 (le projet cible Android ; une cible Windows est
  ajoutée automatiquement sur PC Windows)
- Visual Studio 2022 (17.12 ou plus récent) avec la charge de travail
  **"Développement .NET Multi-plateforme .NET MAUI"**
- SDK .NET (net11.0 : .NET 11 ou la version correspondante utilisée par
  le projet, installée avec Visual Studio)
- SDK Android + émulateur Android (installés automatiquement par
  Visual Studio via la charge de travail MAUI)
- Git pour cloner le dépôt

## Configuration de l'application

- Aucune clé API n'est nécessaire en local.
- Les données sont stockées localement sur l'appareil
  (pas de serveur distant).
- Les notifications locales utilisent le paquet
  `Plugin.LocalNotification` : acceptez l'autorisation de notification
  au premier lancement sur Android 13+ (API 33+).

## Lancer le projet

1. Cloner le dépôt :
   git clone <https://github.com/mariemalbrouqui/Beat-Legend.git>
2. Ouvrir la solution : double-clic sur `Beat_Legend.sln`
3. Laisser Visual Studio restaurer les packages NuGet
   (CommunityToolkit.Mvvm, Microsoft.Maui.Controls, Newtonsoft.Json,
   Plugin.LocalNotification…)
4. En haut de Visual Studio, choisir la cible d'exécution :
   - **Android** → un émulateur (ex. Pixel 5 - API 34)
   - ou **Windows Machine** pour tester sur PC
5. Appuyer sur **F5** (Démarrer le débogage)

## Comptes de démonstration

| Rôle   | Username       | Mot de passe |
|--------|------------------|--------------|
| Admin|     | Alice  |		|C@rtes-g1-4f6fb3b5|
| Client |   | Marie |		|C@rtes-g1-4f6fb3b5|

> Créer un compte via l'écran **Inscription** est également possible.

## Limitations connues

- Application Android uniquement en version finale
  (Windows est une cible de test)
- Données en local : pas de synchronisation entre appareils
- Paiements simulés : aucune transaction réelle
- Notifications locales uniquement (pas de push serveur)
- Version 1.0 : certains écrans peuvent évoluer