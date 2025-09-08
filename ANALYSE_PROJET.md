# ANALYSE DU PROJET ESSETRACK2

## CHAPITRE 1 : VUE D'ENSEMBLE DU PROJET

### 1.1 Description Générale
**ESSETRACK2** est une application de bureau WPF (.NET 8.0) conçue pour la gestion et le suivi d'actifs industriels, d'inspections et de maintenance. Cette application s'adresse aux entreprises industrielles qui ont besoin de gérer leurs équipements, planifier des inspections et suivre les non-conformités (NCR).

### 1.2 Architecture Technique
- **Framework** : .NET 8.0 avec WPF (Windows Presentation Foundation)
- **Base de données** : SQLite avec Entity Framework Core 8.0
- **Pattern** : Architecture MVVM (Model-View-ViewModel)
- **Synchronisation** : Système de synchronisation locale/serveur avec cache local
- **Interface** : Interface utilisateur moderne avec graphiques (LiveCharts)

### 1.3 Fonctionnalités Principales
1. **Gestion des Actifs** : Suivi des équipements industriels avec métadonnées complètes
2. **Gestion Géographique** : Organisation hiérarchique District → Zone → Surface
3. **Gestion des Inspections** : Planification et suivi des inspections d'équipements
4. **Gestion des NCR** : Suivi des non-conformités et actions correctives
5. **Gestion des Tâches** : Attribution et suivi des travaux assignés
6. **Synchronisation** : Système de synchronisation offline/online
7. **Rapports** : Génération de rapports et visualisations

### 1.4 Structure du Projet
```
essetrack2/
├── Models/          # Entités de données
├── ViewModels/      # Logique métier et liaison données
├── Views/           # Interfaces utilisateur
├── Services/        # Services métier et synchronisation
├── Data/            # Contexte de base de données
├── Controls/        # Contrôles personnalisés
├── Converters/      # Convertisseurs de données
└── Assets/          # Ressources (images, logos)
```

## CHAPITRE 2 : DIAGRAMME DE CLASSE

### 2.1 Entités Principales

```mermaid
classDiagram
    %% Interface de base
    class ISyncEntity {
        <<interface>>
        +int Id
        +bool IsSynced
    }

    %% Entités géographiques
    class Client {
        +int Id
        +string Name
        +string Company
        +DateTime CreatedAt
        +DateTime UpdatedAt
    }

    class District {
        +int Id
        +int? clientId
        +string DistrictName
        +string client
        +DateTime? CreatedAt
        +DateTime? UpdatedAt
        +bool? isInserted
        +bool IsSynced
        +bool IsSelected
        +ICollection~Area~ Areas
    }

    class Area {
        +int Id
        +string? Title
        +string? district
        +DateTime? CreatedAt
        +DateTime? UpdatedAt
        +int? DistrictId
        +bool? isInserted
        +bool IsSynced
        +bool IsSelected
        +District District
        +ICollection~Surface~ Surfaces
    }

    class Surface {
        +int Id
        +string SurfaceName
        +DateTime? CreatedAt
        +DateTime? UpdatedAt
        +int? AreaId
        +bool isInserted
        +bool IsSynced
        +bool IsSelected
        +Area area
    }

    %% Entités métier
    class Asset {
        +int Id
        +int? company_id
        +string? inspection_observation
        +string? inspection_recommendation
        +string? facility
        +int? surface_id
        +string? dh
        +string? equipment_id
        +string? serial_number
        +string? crn
        +string? national_board
        +string? equipement_description
        +string? equipement_category
        +string? manufacturer
        +string? date_built
        +string? manway
        +string? status
        +string? service
        +string? inspection_type
        +int? asset_type_id
        +DateOnly? last_inspection_date
        +DateOnly? next_inspection_date
        +DateTime? created_at
        +DateTime? updated_at
        +string? a_number
        +int? cmp_owner_id
        +bool? isInserted
        +bool IsSynced
        +bool IsSelected
    }

    class AssetType {
        +int Id
        +string Name
        +string Description
    }

    class Job {
        +int Id
        +string Name
        +string Company
        +string Title
        +string ETStatus
        +string Owner
        +string Status
        +string Client
        +string District
        +string Area
        +string AssignedTo
        +DateTime DueDate
        +int Assets
        +int AssignedJobs
        +bool IsSynced
    }

    class AssignedJob {
        +int Id
        +int JobId
        +int UserId
        +DateTime AssignedDate
        +string Status
        +bool IsSynced
    }

    class JobItem {
        +int Id
        +int JobId
        +int AssetId
        +string Status
        +DateTime CompletedDate
    }

    class Ncr {
        +int Id
        +int? AssetId
        +int CompanyAssetId
        +string Title
        +string CreationDate
        +string ClosureDate
        +string Note
        +string CreatedAt
        +string UpdatedAt
        +string Status
        +int CompanyId
        +int? OwnerId
        +string CreatedBy
        +int? OwnerJobId
        +int? ClosureId
        +string Image
        +bool IsSynced
        +string ImagePath
    }

    class User {
        +int Id
        +string FirstName
        +string LastName
        +string Email
        +string Role
        +string Password
        +DateTime LastModified
        +string AvatarPath
        +bool IsSynced
    }

    %% Relations
    Client ||--o{ District : has
    District ||--o{ Area : contains
    Area ||--o{ Surface : contains
    Surface ||--o{ Asset : located_on
    Asset ||--o{ Ncr : generates
    Asset ||--o{ JobItem : included_in
    Job ||--o{ AssignedJob : has
    Job ||--o{ JobItem : contains
    User ||--o{ AssignedJob : assigned_to
    AssetType ||--o{ Asset : categorizes

    %% Implémentation des interfaces
    ISyncEntity <|.. Client
    ISyncEntity <|.. District
    ISyncEntity <|.. Area
    ISyncEntity <|.. Surface
    ISyncEntity <|.. Asset
    ISyncEntity <|.. AssetType
    ISyncEntity <|.. Job
    ISyncEntity <|.. AssignedJob
    ISyncEntity <|.. JobItem
    ISyncEntity <|.. Ncr
    ISyncEntity <|.. User
```

### 2.2 Services et Couches

```mermaid
classDiagram
    %% Couche Service
    class ISyncEntity {
        <<interface>>
        +int Id
        +bool IsSynced
    }

    class SyncService {
        +Task SyncEntitiesAsync()
        +Task<bool> IsOnlineAsync()
        +Task UploadPendingChangesAsync()
    }

    class LocalCacheService {
        +Task SaveEntityAsync()
        +Task LoadEntitiesAsync()
        +Task ClearCacheAsync()
    }

    class NetworkService {
        +Task<bool> CheckConnectionAsync()
        +Task<string> GetDataAsync()
        +Task PostDataAsync()
    }

    class UserService {
        +Task<User> AuthenticateAsync()
        +Task<bool> ValidateUserAsync()
        +Task UpdateUserAsync()
    }

    class SearchService {
        +Task<IEnumerable> SearchAssetsAsync()
        +Task<IEnumerable> SearchJobsAsync()
        +Task<IEnumerable> SearchNcrsAsync()
    }

    %% Couche ViewModel
    class InspectionViewModel {
        +ObservableCollection Assets
        +ObservableCollection Surfaces
        +ICommand SaveCommand
        +ICommand SearchCommand
        +ICommand SyncCommand
    }

    %% Relations
    SyncService --> LocalCacheService
    SyncService --> NetworkService
    InspectionViewModel --> SyncService
    InspectionViewModel --> SearchService
    InspectionViewModel --> UserService
```

## CHAPITRE 3 : ANALYSE ARCHITECTURALE

### 3.1 Points Forts
- **Architecture MVVM** bien structurée
- **Système de synchronisation** robuste pour le travail offline
- **Gestion des états** avec INotifyPropertyChanged
- **Séparation des responsabilités** claire
- **Support multi-utilisateur** avec gestion des rôles

### 3.2 Domaines d'Application
- **Industrie pétrolière et gazière**
- **Centrales électriques**
- **Installations industrielles**
- **Gestion de maintenance préventive**
- **Conformité réglementaire**

### 3.3 Technologies Utilisées
- **.NET 8.0** : Framework moderne et performant
- **WPF** : Interface utilisateur riche et responsive
- **Entity Framework Core** : ORM pour la persistance des données
- **SQLite** : Base de données légère et portable
- **LiveCharts** : Visualisation de données avancée

### 3.4 Fonctionnalités Avancées
- **Synchronisation bidirectionnelle** client-serveur
- **Cache local intelligent** pour le travail offline
- **Gestion des images** et documents attachés
- **Système de pagination** pour les grandes listes
- **Recherche avancée** multi-critères
- **Gestion des permissions** et rôles utilisateur

## CONCLUSION

Le projet ESSETRACK2 représente une solution complète et professionnelle pour la gestion d'actifs industriels. Son architecture MVVM, son système de synchronisation robuste et sa gestion géographique hiérarchique en font un outil puissant pour les entreprises industrielles nécessitant un suivi rigoureux de leurs équipements et inspections.

L'application démontre une excellente maîtrise des patterns de conception modernes et des technologies .NET, tout en offrant une expérience utilisateur intuitive et des fonctionnalités métier avancées. 