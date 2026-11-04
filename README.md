# MantapBases

A Form 4 mathematics learning portal for practising number bases, built for the APU Year 2 Semester 2 Web Application assignment.

Students work through lessons, attempt topic-based quizzes, and review their answers. Administrators maintain the question bank and track student performance.

## Learning flow

**Choose a topic → Complete lessons → Attempt a quiz → View results → Review answers**

The starter content covers:

- **Base 2 — Binary:** place values, conversions, addition, and subtraction.
- **Base 8 — Octal:** conversions and arithmetic.
- **Base 5 — Quinary:** conversions and arithmetic.
- **Operations & Conversions:** mixed-base calculations and HOTS questions.

## Features

### Student portal

- Registration, login, and a dashboard with lesson progress and recent results.
- Topic lessons with completion tracking and a base converter.
- Quiz selection that unlocks a topic's quiz after its lessons are complete.
- Multiple-choice questions, a countdown, and a question navigator for revisiting answers.
- Server-side grading, saved results, and protection against duplicate submissions.
- Answer review showing submitted answers, correctness, and worked explanations for mistakes.
- Progress history, improvement tips, personal notes, and a rating/comment form.

### Admin portal

- Dashboard with quiz activity and performance summaries.
- Topic and question management.
- Student account management and individual progress records.
- Settings for quiz length, time limits, attempt limits, pass marks, and answer visibility.
- Reports and database inspection through the settings page.

## Run locally

The current application is **`MantapBasesWebForm`**, an ASP.NET Web Forms project targeting **.NET Framework 4.7.2**.

### Requirements

- Windows and Visual Studio with the **ASP.NET and web development** workload.
- The **.NET Framework 4.7.2 targeting/developer pack**.
- **SQL Server Express LocalDB**, with an instance named `MSSQLLocalDB`.
- NuGet package restore and IIS Express, normally available through the Visual Studio setup.

### Start the application

1. Open **`MantapBasesWebForm/MantapBasesWebForm.slnx`** in Visual Studio. If your version cannot open `.slnx` files, open `MantapBasesWebForm/MantapBasesWebForm.csproj` instead.
2. Restore NuGet packages and build the project.
3. Set **MantapBasesWebForm** as the startup project if needed.
4. Select **IIS Express** and press **Ctrl + F5**.
5. Open the URL shown by Visual Studio. The checked-in development addresses are:
   - [HTTP: localhost:53906](http://localhost:53906/Default.aspx)
   - [HTTPS: localhost:44355](https://localhost:44355/Default.aspx)

Database tables and starter content are initialized automatically as the application and relevant modules start. No manual SQL import is required. The LocalDB connection is configured in `MantapBasesWebForm/Web.config`:

```text
Server=(localdb)\MSSQLLocalDB;Database=MantapBases;Trusted_Connection=True;MultipleActiveResultSets=true
```

The root-level `MantapBases.slnx` opens a separate Razor Pages prototype targeting .NET 10. Open the solution **inside `MantapBasesWebForm`** for the application described here; Web Forms runs through IIS Express rather than `dotnet run`.

### Demo accounts

These accounts are seeded when the `Users` table is empty. Existing accounts and changed passwords are not reset on startup.

| Login tab | Username | Password |
| --- | --- | --- |
| Student | `danial_spm24` | `demo1234` |
| Admin | `admin` | `demo1234` |

The app also supports sample activity for demonstration. These credentials are for local assignment demonstrations.

## Try the quiz flow

1. Sign in using the **Student** tab.
2. Open **Topics**, choose a topic, and finish its lessons.
3. Open **Questions / Quiz**, select the unlocked topic, and start.
4. Answer the questions, revisit answers using the navigator, and submit.
5. Open **Review answers** to see mistakes and worked solutions.
6. Check **My Progress** for the saved attempt.
7. Sign in as admin and use **Manage Students → Progress** beside that student to see the same attempt.

Default quiz settings are a **50% pass mark**, **20-minute limit**, **3 attempts per topic**, and **up to 10 questions**. The starter bank has six questions per topic, so a starter quiz contains six questions. Administrators can change the settings and question bank.

## Project structure

```text
MantapBasesWebForm/
├── Data/                    Database access, authentication, lessons, and quiz logic
├── App_Start/               Routing and asset bundles
├── Admin.master             Shared admin layout
├── Pupil.master             Shared student layout
├── PupilDashboard.aspx      Student home
├── PupilTopics.aspx         Topic selection
├── PupilLesson.aspx         Lessons and completion tracking
├── AttemptQuiz.aspx         Quiz selection
├── QuizQuestion.aspx        Question and answer navigation
├── QuizResult.aspx          Saved score and result summary
├── AnswerReview.aspx        Submitted answers and worked explanations
├── PupilProgress.aspx       Quiz history and topic performance
├── QuizFeedback.aspx        Improvement tips and personal notes
├── PupilFeedback.aspx       Earlier feedback view and rating/comment form
├── Manage*.aspx             Admin topic, question, and student management
├── Settings.aspx            Admin configuration and reports
├── css/                     Page styles
└── js/                      Client-side interactions
```

Submitted attempts and answers are stored in SQL Server. Unfinished quizzes are kept in the current server session and may be lost if the application restarts.

## Current limitations

- The admin sidebar's **Progress Records** link and dashboard's **View All Records** link are placeholders. Individual records work through **Manage Students → Progress**.
- The student **Profile** link points to a page that has not been added yet.
- Student ratings and comments are stored in `PupilFeedback`; an admin viewer has not been implemented.
- Older demo attempts do not contain the student's original submitted answer. Answer review labels those answers as not recorded.
- AI-generated improvement reports are planned. The current improvement advice uses built-in rules and makes no AI API calls.

## Troubleshooting

| Problem | What to check |
| --- | --- |
| Missing `bin/roslyn/csc.exe` | Restore NuGet packages, then rebuild the Web Forms project before launching again. |
| Cannot connect to LocalDB | Confirm SQL Server Express LocalDB is installed and the `MSSQLLocalDB` instance is available. Check `Web.config`. |
| Web application build targets or framework references are missing | Install the ASP.NET workload and .NET Framework 4.7.2 targeting pack in Visual Studio. |
| A quiz is locked | Complete all lessons for that topic first. |
| A quiz cannot be attempted again | Check the per-topic attempt limit in the admin settings. |
| Correct answers are hidden | Check **Show answers after quiz** in the admin settings. |
