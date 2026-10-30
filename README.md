# CricketScoringApp

A cricket club management system built as the final project for the ComIT .NET Core program. The app pairs a public club website (fixtures, results, stats) for staff to manage matches and score them live, ball by ball.

## Tech Stack

- C# and .NET 10, ASP.NET Core MVC with Razor views
- Entity Framework Core with a SQLite database
- Cookie authentication with role claims, passwords hashed with ASP.NET Core's `IPasswordHasher`
- Bootstrap 5 for layout, Alpine.js for page behaviour, axios for background requests

## User Roles

| Role   | Access                                                 |
| ------ | ------------------------------------------------------ |
| Admin  | Manage teams, players; assign scorers; full access     |
| Scorer | Create Match and Run live scoring for assigned matches |

## Screens

1. Public Home
2. Register
3. Login
4. Access Denied
5. Teams
6. Players
7. Create Match
8. Select Match
9. Scorer Page
10. Matches
11. Scoreboard

## Security

- Passwords are hashed and never stored in plain text.
- Every form and background request that changes data carries an antiforgery token.
- Roles are checked on the server for every protected page, not just hidden in the menu.
- Input is validated on the server, including the batter and bowler chosen for each ball.

## Known limitations

- An innings is "all out" after 10 wickets, so teams should have 11 players.
- The batter on strike is chosen by the scorer after odd runs and at the end of each over. It does not change automatically.
- The public pages check for new balls every few seconds, so they are not instant.
- Team A always bats first. There is no toss.

## Author

Eliza Pradhan
[LinkedIn](https://linkedin.com/in/eliza-pradhan/) | [GitHub](https://github.com/Elizapr)
