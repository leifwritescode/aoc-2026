# Advent of Code 2026

This year, I'm going to be solving the puzzles with F#.

The answers given are specific to my inputs, and listed for posterity. The inputs themselves are not provided.

## Usage

To run the project, execute `dotnet run <integer>` from the `Aoc` subdirectory, where `<integer>` is a whole number between 1 and 12 inclusive.

## Day 1: Dusty Shed

The input is a list of integers, one per line. Read all lines, map to integers, and count by ID. For part 1, sort the resulting sequence of tuples descending; and part 2, sort ascending. Take the top 3 values and multiply for the solution in both cases.

### Answers

| Part 1 | Part 2 |
| --- | --- |
| 399060480 | 539944710 |

### Performance

| Parse | Part 1 | Part 2 |
| --- | --- | --- |
| 1ms | 6ms | <0ms |

## Day 2: Fulminating Farmland

The input is a sequence of characters representing instructions in a program. The program instructs a robot to move from its current waypoint to the next waypoint described by the instruction. The result of the instruction is the distance between the two waypoints. Parse the input by converting from a string to a character sequence and prepend our starting `red` waypoint. Assign the waypoints a simple incrementing position where `r` is `0`, `o` is `1`, etc. Define a step function, where a step is `6` if the target waypoint is the same as our current waypoint, or `next - current + 6` if the target falls behind us in the sequence, or `next - current` if it is in front of us.

For part 1, process the sequence pairwise and fold into an accumulator using the step function.

For part 2, sort the instructions based on the maximum possible distance between each (such that a sequence of unique values would maximally be `rvbgyo` given our starting position of `r`) descending and then fold as part 1.

### Answers

| Part 1 | Part 2 |
| --- | --- |
| 3937 | 6397 |

### Performance

| Parse | Part 1 | Part 2 |
| --- | --- | --- |
| 2ms | 3ms | 6ms |

## Day 3: Foggy Forest

The input is a two-dimensional map consisting of the characters `.` (representing a blank space) and `#` (representing a tree). Parse the input by recording the positions of `#` as coordinates, where `(0, 0)` is the top-left extent of the map. Our goal is to determine how many squares can be formed where there is a tree at each corner. Given two points in grid-space `p1` and `p2`, we can compute the remaining two corners of a square of arbitrary rotation as so:

```
v12 = p2 - p1
v13 = (v12_y * -1, v12_x)
p3 = p1 + v13
p4 = p3 + v12
```

Then, we simply determine if `p3` and `p4` also exist in grid-space. If so, we have found a square. For part 1, we determine the valid `p2` candidates for a given `p1` such that `p1_x < p2_x` and `p1_y = p2_y` and apply the computation above. For part 2, we determine valid `p2` candidates for a given `p1` such that `p1_x < p2.x` and `p1_y <= p2_y` and apply the computation similarly. In both instances, the solution is the count of squares discovered in this way.

### Answers

| Part 1 | Part 2 |
| --- | --- |
| 400 | 2228 |

### Performance

| Parse | Part 1 | Part 2 |
| --- | --- | --- |
| 12ms | 239ms | 590ms |

## Day 4: ???

???

### Answers

| Part 1 | Part 2 |
| --- | --- |
| ??? | ??? |

### Performance

| Parse | Part 1 | Part 2 |
| --- | --- | --- |
| ??? | ??? | ??? |

## Day 5: ???

???

### Answers

| Part 1 | Part 2 |
| --- | --- |
| ??? | ??? |

### Performance

| Parse | Part 1 | Part 2 |
| --- | --- | --- |
| ??? | ??? | ??? |

## Day 6: ???

???

### Answers

| Part 1 | Part 2 |
| --- | --- |
| ??? | ??? |

### Performance

| Parse | Part 1 | Part 2 |
| --- | --- | --- |
| ??? | ??? | ??? |

## Day 7: ???

???

### Answers

| Part 1 | Part 2 |
| --- | --- |
| ??? | ??? |

### Performance

| Parse | Part 1 | Part 2 |
| --- | --- | --- |
| ??? | ??? | ??? |

## Day 8: ???

???

### Answers

| Part 1 | Part 2 |
| --- | --- |
| ??? | ??? |

### Performance

| Parse | Part 1 | Part 2 |
| --- | --- | --- |
| ??? | ??? | ??? |

## Day 9: ???

???

### Answers

| Part 1 | Part 2 |
| --- | --- |
| ??? | ??? |

### Performance

| Parse | Part 1 | Part 2 |
| --- | --- | --- |
| ??? | ??? | ??? |

## Day 10: ???

???

### Answers

| Part 1 | Part 2 |
| --- | --- |
| ??? | ??? |

### Performance

| Parse | Part 1 | Part 2 |
| --- | --- | --- |
| ??? | ??? | ??? |

## Day 11: ???

???

### Answers

| Part 1 | Part 2 |
| --- | --- |
| ??? | ??? |

### Performance

| Parse | Part 1 | Part 2 |
| --- | --- | --- |
| ??? | ??? | ??? |

## Day 12: ???

???

### Answers

| Part 1 | Part 2 |
| --- | --- |
| ??? | ??? |

### Performance

| Parse | Part 1 | Part 2 |
| --- | --- | --- |
| ??? | ??? | ??? |
