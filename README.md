# KeypadPhone :iphone:
Among the different types of C# applications, I chose the C# Console App because it takes the minimum development time so that I can focus more on problem-solving rather than UI building.

This is the console UI of the KeypadPhone application:

![console UI](./assets/images/CodingChallenge.KeypadPhone.png)

## Data Format :game_die:
I don't want to include the data logic inside the main file. So, I created `./constants/KeypadConstant.cs` so that I could easily access the letter like so:
```csharp
string desiredLetter = KeypadConstant.Dataset[key][counter];
```

First of all, I imagined the data format to store Keypad Phone letters like so:
```json
{
  "1": {
    "1": "A",
    "2": "B",
    "3": "C"
  },
  "2": {
    "1": "D",
    "2": "E",
    "3": "F"
  }
}
```
After that, I asked `ChatGPT` to know which is the best approach to accomplish key-value access. It gave me C# Dictionary approach.

`ChatGPT link` : [Click me to see the conversation with AI!](https://chatgpt.com/share/69281c1b-82cc-8013-9aab-fed3d3f86a51)

## Implementation :computer:
I approached the problem by breaking down into smaller cases, and I incrementally built the application:
- not same key (e.g. "222334#")
- same key (e.g. "222 2 22#")
- include space (e.g. "203#")
- cycle back feature (e.g. "2222222222#")
- delete letter (e.g. "222*335#")

### :star2: Not same key case
The logic is straightforward. I added the condition to decide whether to append the letter.
#### Pseudocode
```
if currentKey != previousKey:
    // append letter
else:
    // increase counter
```

### :star2: Same key case
1 second gap between the same key was assumed as " " as it is mentioned in the challenge question.
#### Pseudocode
```
if input[index] == " ":
    // append letter
```

### :star2: Include space case
0 is the space character. So, I designed the code so that the user could press 0 multiple times.
#### Pseudocode
```
if currentKey == 0:
    for (i = 0; i < counter; i++):
        // append " "
```

### :star2: Cycle back feature case
The user could press the same key multiple times. At that time, the program should cycle back to the start.
#### Pseudocode
```
while (counter > keyMaxCount):
    counter -= keyMaxCount;
```

### :star2: Delete letter case
To delete the last letter, that letter must be appended first. So, there are 2 logics for delete feature.
#### Pseudocode
```
def DeleteLastLetter():
    1. append letter
    2. substring to remove last letter
```

## Testing :construction:
Writing unit test cases was the first time for me. I researched how to write test cases especially on `YouTube`. After a number of tutorials, I found the way out. I used `XUnit` C# testing framewok and all the tests passed as expected.
#### Pseudocode
```
def Test_KeypadPhone():
    1. Arrange
    2. Act
    3. Assert
```

## Future Improvements :sparkles:
- `Small and Capital letters support`: If I had more time, I would consider both small and capital letter feature. I think it could be easily done by adding an additional condition.
- `integrate with GUI`: If I had more time, I would integrate the current logic with UI. I assume some modifications could be done to the current codebase for seamless integration.

## Bug Fixing with AI :speech_balloon:
- `Last letter group bug` : [See how I fixed last group not appending issue](https://chatgpt.com/share/6928a071-17a4-8013-a854-6da2048be64d)
- `Learn new language` : [See how I asked AI to help me with an unfamiliar language](https://chatgpt.com/share/6928a15e-6ad0-8013-8ed9-3bdd84294a77)
- `Choose testing framework` : [See how I discussed with AI to pick one framework](https://chatgpt.com/share/6928a1dc-f21c-8013-99c9-e481fbd76567)
