using Xunit;

namespace CodeRefactoring.Tests
{
    public class FileProcessorTests
    {
        [Fact]
        public async Task ProcessDirectoryAsync_ShouldApplyAllThreeActions()
        {
            // Arrange
            var processor = new FileProcessor();
            string testDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(testDirectory);

            string testFile = Path.Combine(testDirectory, "TestClass.cs");
            string inputContent = @"using System;
                                    using System.Threading.Tasks;
                                    using System.Collections.Generic;

                                    public class UserVm
                                    {
                                        public List<UserVm> UserVms { get; set; }
                                        public UserDto UserDto { get; set; }
                                        public List<UserDto> UserDtos { get; set; }

                                        public async Task<int> Calculate(int x)
                                        {
                                            var testVm = new UserVm();
                                            var testDto = new UserDto();
                                            return await Task.FromResult(x * 2);
                                        }
                                        public async Task ProcessData()
                                        {
                                            await Task.Delay(100);
                                        }
                                        public void RegularMethod()
                                        {
                                            Console.WriteLine(""Hello"");
                                        }
                                        public void AnotherMethod()
                                        {
                                            Console.WriteLine(""World"");
                                        }
                                    }";

            await File.WriteAllTextAsync(testFile, inputContent);

            try
            {
                // Act
                await processor.ProcessDirectoryAsync(testDirectory);

                // Assert
                string result = await File.ReadAllTextAsync(testFile);

                // Verify Action A: Async suffix was added
                Assert.Contains("CalculateAsync", result);
                Assert.Contains("ProcessDataAsync", result);
                Assert.DoesNotContain("Calculate(", result);
                Assert.DoesNotContain("ProcessData()", result);

                // Verify Action B: Naming conventions were fixed
                Assert.Contains("UserVM", result);
                Assert.Contains("UserVMs", result);
                Assert.Contains("UserDTO", result);
                Assert.Contains("UserDTOs", result);
                Assert.DoesNotContain("UserVm", result);
                Assert.DoesNotContain("UserVms", result);
                Assert.DoesNotContain("UserDto", result);
                Assert.DoesNotContain("UserDtos", result);

                // Verify Action C: Blank lines were added between methods
                Assert.Matches(@"\}\s*\n\s*\n\s*public", result.Replace("\r\n", "\n"));
                Assert.DoesNotContain("}\n    public", result);
            }
            finally
            {
                // Cleanup
                if (Directory.Exists(testDirectory))
                    Directory.Delete(testDirectory, true);
            }
        }

        [Fact]
        public async Task ProcessDirectoryAsync_ShouldNotModifyFilesWhenNoChangesNeeded()
        {
            // Arrange
            var processor = new FileProcessor();
            string testDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(testDirectory);

            string testFile = Path.Combine(testDirectory, "CorrectClass.cs");
            string correctContent = @"using System;
                                    using System.Threading.Tasks;

                                    public class CorrectClass
                                    {
                                        public async Task<int> CalculateAsync(int x)
                                        {
                                            var userVM = new UserVM();
                                            var userDTO = new UserDTO();
                                            return await Task.FromResult(x * 2);
                                        }

                                        public async Task ProcessDataAsync()
                                        {
                                            await Task.Delay(100);
                                        }

                                        public void RegularMethod()
                                        {
                                            Console.WriteLine(""Hello"");
                                        }
                                    }";

            await File.WriteAllTextAsync(testFile, correctContent);
            var originalLastWriteTime = File.GetLastWriteTime(testFile);

            try
            {
                // Act
                await processor.ProcessDirectoryAsync(testDirectory);

                // Assert
                var newLastWriteTime = File.GetLastWriteTime(testFile);
                Assert.Equal(originalLastWriteTime, newLastWriteTime); // File should not be modified

                string result = await File.ReadAllTextAsync(testFile);
                Assert.Contains("CalculateAsync", result);
                Assert.Contains("ProcessDataAsync", result);
                Assert.Contains("userVM", result);
                Assert.Contains("userDTO", result);
            }
            finally
            {
                if (Directory.Exists(testDirectory))
                    Directory.Delete(testDirectory, true);
            }
        }

        [Fact]
        public async Task ProcessDirectoryAsync_ShouldHandleInvalidDirectory()
        {
            // Arrange
            var processor = new FileProcessor();
            string invalidPath = @"C:\NonExistentDirectory\123456789";

            // Act & Assert
            await Assert.ThrowsAsync<DirectoryNotFoundException>(() => processor.ProcessDirectoryAsync(invalidPath));
        }

        [Fact]
        public async Task ProcessDirectoryAsync_ShouldProcessMultipleFiles()
        {
            // Arrange
            var processor = new FileProcessor();
            string testDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(testDirectory);

            // Create multiple test files
            string[] fileContents = {
                @"public class ServiceVm { public async Task Process() { } }",
                @"public class ModelDto { public async Task Calculate() { } }",
                @"public class Helper { public void Method1() { } public void Method2() { } }"
            };

            for (int i = 0; i < fileContents.Length; i++)
            {
                string testFile = Path.Combine(testDirectory, $"TestFile{i}.cs");
                await File.WriteAllTextAsync(testFile, fileContents[i]);
            }

            try
            {
                // Act
                await processor.ProcessDirectoryAsync(testDirectory);

                // Assert - Check all files were processed
                var processedFiles = Directory.GetFiles(testDirectory, "*.cs");
                foreach (var file in processedFiles)
                {
                    string content = await File.ReadAllTextAsync(file);
                    Assert.DoesNotContain("ServiceVm", content);
                    Assert.DoesNotContain("ModelDto", content);
                }
            }
            finally
            {
                if (Directory.Exists(testDirectory))
                    Directory.Delete(testDirectory, true);
            }
        }
    }
}