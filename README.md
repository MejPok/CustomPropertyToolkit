# CustomPropertyToolkit

CustomPropertyToolkit is a custom validation library that can turn annotated fields into observable properties and adds validation code at compile time. The goal is to keep model code focused on its data while still making property changes and validation state available to a UI.
The validation can be either used as an libary API or in MVVM with attributes on fields.

The repository includes the validation core, generator, its attribute definitions, a small WPF sample, and xUnit tests. The sample is useful for seeing the generated members in a UI scenario;

## Install

Install it with:

```sh
dotnet add package CustomPropertyToolkit
```

During development, you can build and pack the generator project from the repository root:

```sh
dotnet pack ./Generator/Generator.csproj --configuration Release
```

## Basic usage

Mark a field with `[AutoProperty]`. The generator creates a public property whose name is derived from the field name (`_name` becomes `Name`). The containing type must be declared `partial` so the generated members can be added to it.

```csharp
using Attributes.Types;

namespace MyApp;

public partial class Person
{
    [AutoProperty]
    private string _name = "Ada";
}
```

The generated property exposes the backing field and raises `PropertyChanged` when its value changes. The generated partial class implements `INotifyPropertyChanged` and declares the event if the original type does not already implement the interface.

## Validation

Validation can either be used on AutoProperty fields or standalone through Validation.Core 
Example of validation API:

```csharp
using Validation.Core;

public partial class Person
{
    public string Name {get; set;}
    
    public bool AssignName(string newName){
        var rule = new MaxLengthRule(20); //sets the maximum allowed length of a string to 20

        var result = rule.Validate(newName);

        return result.IsValid;
    }
}
```

You can also use rule sets to impose multiple rules at once:

```csharp
using Validation.Core;

public partial class Person
{
    public string Name {get; set;}
    
    public bool AssignName(string newName){
        var ruleset = new ValidationRuleSet<string>();

        ruleset.AddValidationRule(new MaxLengthRule(5));
        ruleset.AddValidationRule(new NumbersOnlyRule()); //check whether there are only numbers


        var result = ruleset.Validate(newName); 

        return result.IsValid;
    }
}
```

Validation attributes are placed on the same field as `[AutoProperty]`. The generator creates a `{Property}ValidationResults` collection and a `{Property}IsValid` property. When a new value is assigned, it clears the previous results, runs the configured rules, and raises change notifications for the property and its validity state.

```csharp
using Attributes.Types;

public partial class Person
{
    [AutoProperty]
    [MaxLength(40)]
    private string _name = "Ada";
}
```

Changing the setting behaviour of MaxLength rule. This changes the default invalid setting behaviour of MaxLength. Now you will be able to go beyond max length.

```csharp
using Attributes.Types;

public partial class Person
{
    [AutoProperty]
    [MaxLength(40, Behavior = ValidationBehavior.AllowInvalid)]
    [MinLength(2)]
    private string _name = "Ada";
}
```
Some attributes and validation rules implement automatic dependency on other properties. In this scenario, Message gets revalidated everytime the IntMessage changes.

```csharp
    public partial class MainWindow : Window //class must be partial for the source generator to work
    {
        //Implementing INotifyPropertyChanged is not necessary, the source generator will automatically implement it for you, if u do, then it isnt a problem aswell.

        [AutoProperty]
        [MaxLength(14, Behavior = ValidationBehavior.Strict)]
        [MinLength(2, Behavior = ValidationBehavior.AllowInvalid)]
        [NumbersOnly(Behavior = ValidationBehavior.AllowInvalid)]
        [CompareTo(nameof(IntMessage), ComparatorEnum.LessThan)]
        public string message = "hey";

        [AutoProperty]
        [NumbersOnly]
        [MaxLength(5)]
        public string intMessage = "20";

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }
    }
```

Available validation attributes/rules are:

| Attribute | Purpose |
| --- | --- |
| `MaxLength(length)` | Checks a value against a maximum length. |
| `MinLength(length)` | Checks a value against a minimum length. |
| `NumbersOnly` | Checks that a value contains only numeric characters. |
| `Email` | Checks an email address. |
| `PhoneNumber` | Checks a phone number. |
| `ValueRange(min, max)` | Checks a numeric value against a range; it also has a constructor that accepts property names. |
| `CompareTo(propertyName, comparator)` | Compares a value with another property using `ComparatorEnum`. |
| `Regex(regexExpression)` | Compares the value against regex. |
| `Required` | Checks whether value is not empty/null or has whitespace only. |
| `Url` | Checks whether the value is a valid url. |



`MaxLength` and `NumbersOnly` default to strict behavior: an invalid value is not assigned. The other validation attributes default to allowing the value while reporting invalid results. The validation behavior can be configured on an attribute with its `Behavior` named argument or set as a default on a class with `DefaultValidationBehavior`.

You can create your own validation rules and attributes using the public interfaces.

## Current constraints

- Types receiving generated members must be `partial` classes.
- The generator currently skips static fields.
- Generated properties are public and use the field type.
- Validation runs in the generated property setter, so assigning the backing field directly bypasses it.
- This project is under active development; package APIs and behavior may change before a stable release.

## Repository layout

| Directory | Contents |
| --- | --- |
| `Validation.Core/` | Validation rules and behaviour |
| `Generator/` | Roslyn incremental source generator and generating validation from rules. |
| `CustomPropertyToolkit.Attributes/` | Attributes paired to rules used by generator. |
| `Sample/` | WPF example application. |
| `Testing/` | xUnit tests for generator output and validation rules. |

## Building and tests

Build the solution and run the test project from the repository root:

```sh
dotnet build ./CustomPropertyToolkit.slnx --configuration Release
dotnet test ./Testing/Testing.csproj --configuration Release
```

## License

This project is licensed under the MIT License. See [LICENSE.txt](LICENSE.txt).
