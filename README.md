# Expenses

## Тема: Облік особистих витрат

Expenses — вебзастосунок для обліку особистих витрат.
Він дозволятиме додавати, переглядати та видаляти записи
про витрати, розподіляти їх за категоріями.
Застосунок призначений для людей, які хочуть контролювати
свої фінанси та планувати бюджет.
## Особливість проєкту

Контроль бюджету та виявлення перевитрат.
Застосунок порівнюватиме фактичну суму витрат із запланованою
та повідомлятиме користувача про перевищення бюджету.
Це допоможе контролювати фінанси та уникати зайвих витрат.


## Діаграма класів

```mermaid
classDiagram
    class Expense {
        +int Id
        +string Title
        +decimal Amount
        +decimal PlannedAmount
        +DateOnly SpentOn
        +string Comment
        +bool IsNecessary
        +PaymentMethod PaymentMethod
        +int CategoryId
        +int AccountId
    }

    class Category {
        +int Id
        +string Name
    }

    class Account {
        +int Id
        +string Name
    }

    class PaymentMethod {
        <<enumeration>>
        Cash
        Card
        BankTransfer
    }

    Category "1" --> "*" Expense
    Account "1" --> "*" Expense
    Expense --> PaymentMethod
```
