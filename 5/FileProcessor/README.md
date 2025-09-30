FileProcessor  
This C# project processes `.cs` files within a folder (and its subfolders), applying three specific transformations automatically.

Features  
- **Rename async methods without the Async suffix:** Detects methods marked as `async` whose name does not end with `Async` and renames them.
- **Rename suffixes Vm, Vms, Dto, Dtos:** Replaces these suffixes with their uppercase versions: `VM`, `VMs`, `DTO`, `DTOs`.
- **Insert blank lines between consecutive methods:** Ensures there is a blank line between methods to improve readability.

Tests  
Unit tests are included in `FileProcessorTests.cs` to validate all transformations. The tests cover:
- Applying all three actions to files in a directory.
- Ensuring files are not modified if no changes are needed.
- Handling invalid directories gracefully.
- Processing multiple files in a directory.

xUnit is used as the testing framework.

How to run the tests  
1. Clone the repo:
    ```bash
    git clone https://github.com/JonaDurante/WheelzyChalenge.git
    ```
2. Navigate to the project directory:
    ```bash
    cd FileProcessor
    ```
3. Run the tests from the root of the project (where the `.csproj` file is located):
    ```bash
    dotnet test
    ```
4. Alternatively, you can run the tests from Visual Studio:  
   - Open the `FileProcessorTests.cs` file, right-click on the class or test method name, and select **Run Tests**.

NuGets used  
- xUnit  
- xUnit.runner.visualstudio  
- Microsoft.NET.Test.Sdk