# Running async work concurrently

Решения на 20-те задачи от Async & Await – Running Tasks Together.

## Стартиране

Необходим е .NET SDK 8 или по-нов и .NET 8 runtime.

Един console проект, отделен namespace и async Main за всяка задача.
По подразбиране се изпълнява Exercise01.Program.

```powershell
dotnet build ConcurrentTasksExercises -t:Rebuild -p:StartupObject=Exercise01.Program
dotnet run --project ConcurrentTasksExercises --no-build

dotnet build ConcurrentTasksExercises -t:Rebuild -p:StartupObject=Exercise20.Program
dotnet run --project ConcurrentTasksExercises --no-build
```

Промени номера от 01 до 20. Rebuild гарантира, че смяната на входната точка се прилага.
Във Visual Studio избери проекта → Properties → Application → Startup object.
Задачи 11, 12 и 13 четат число от конзолата. Задачи 7, 12 и 16 изискват интернет и използват JSONPlaceholder.
Файловете от задачи 8 и 20 се записват до изпълнимия файл: `ConcurrentTasksExercises/bin/Debug/net8.0/`.
Времената са приблизителни; редът на клиентите в задача 18 и редовете в log.txt може да се различават.

## Задачи

| № | Файл | Тема |
|---|---|---|
| 1 | [TwoCoffees](ConcurrentTasksExercises/Exercise01_TwoCoffees.cs) | Task.WhenAll |
| 2 | [Breakfast](ConcurrentTasksExercises/Exercise02_Breakfast.cs) | Task.WhenAll |
| 3 | [StillSlow](ConcurrentTasksExercises/Exercise03_StillSlow.cs) | Task.WhenAll |
| 4 | [DiceForThreePlayers](ConcurrentTasksExercises/Exercise04_DiceForThreePlayers.cs) | Task.WhenAll |
| 5 | [WeatherInThreeCities](ConcurrentTasksExercises/Exercise05_WeatherInThreeCities.cs) | Task.WhenAll |
| 6 | [GradingInALoop](ConcurrentTasksExercises/Exercise06_GradingInALoop.cs) | Task.WhenAll |
| 7 | [ThreePostsAtOnce](ConcurrentTasksExercises/Exercise07_ThreePostsAtOnce.cs) | Task.WhenAll |
| 8 | [SchoolWeekFiles](ConcurrentTasksExercises/Exercise08_SchoolWeekFiles.cs) | Task.WhenAll |
| 9 | [FastestPizza](ConcurrentTasksExercises/Exercise09_FastestPizza.cs) | Task.WhenAny |
| 10 | [WhenAnyReturnsATask](ConcurrentTasksExercises/Exercise10_WhenAnyReturnsATask.cs) | Task.WhenAny |
| 11 | [Timeout](ConcurrentTasksExercises/Exercise11_Timeout.cs) | Task.WhenAny |
| 12 | [DownloadWithATimeout](ConcurrentTasksExercises/Exercise12_DownloadWithATimeout.cs) | Task.WhenAny |
| 13 | [TicketCheck](ConcurrentTasksExercises/Exercise13_TicketCheck.cs) | Exceptions and HTTP |
| 14 | [LostException](ConcurrentTasksExercises/Exercise14_LostException.cs) | Exceptions and HTTP |
| 15 | [OneFailsTheOthersFinish](ConcurrentTasksExercises/Exercise15_OneFailsTheOthersFinish.cs) | Exceptions and HTTP |
| 16 | [WhichPostsExist](ConcurrentTasksExercises/Exercise16_WhichPostsExist.cs) | Exceptions and HTTP |
| 17 | [AwaitInsideLock](ConcurrentTasksExercises/Exercise17_AwaitInsideLock.cs) | SemaphoreSlim |
| 18 | [FittingRoom](ConcurrentTasksExercises/Exercise18_FittingRoom.cs) | SemaphoreSlim |
| 19 | [ForgottenRelease](ConcurrentTasksExercises/Exercise19_ForgottenRelease.cs) | SemaphoreSlim |
| 20 | [SafeLogFile](ConcurrentTasksExercises/Exercise20_SafeLogFile.cs) | SemaphoreSlim |

## Проверка

```powershell
pwsh -File scripts/Verify.ps1
```

Проверката компилира и стартира всичките 20 входни точки, сравнява изхода,
проверява файловете и повтаря задача 20 пет пъти. HTTP проверките използват
истинския API; резултатите зависят от достъпността му.

