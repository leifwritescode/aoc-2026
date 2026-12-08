# Advent of Code 2026

This year, I'm going to be solving the puzzles with F#.

The answers given are specific to my inputs, and listed for posterity. The inputs themselves are not provided.

Performance figures given are the average of 10 runs on an Apple Silicon M3 Max.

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
| 1ms | 6ms | <1ms |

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

The input is a two-dimensional map consisting of the characters `.` (representing a blank space) and `#` (representing a tree). Parse the input by recording the positions of `#` as coordinates, where `(0, 0)` is the top-left extent of the map, positive `x` extends to the right, and positive `y` extends down. Our goal is to determine how many squares can be formed where there is a tree at each corner. Given two points in grid-space `p1` and `p2`, we can compute the remaining two corners of a square of arbitrary rotation as so:

```
v12 = p2 - p1
v13 = (v12_y * -1, v12_x)
p3 = p1 + v13
p4 = p3 + v12
```

If `p3` and `p4` also exist in grid-space, we have found a square.

For part 1, we determine the valid `p2` candidates for a given `p1` (such that `p1_x < p2_x` and `p1_y = p2_y`), apply the function given above, and return the count of any such squares discovered.

For part 2, as part 1 except we constrain candidates of `p2` such that  `p1_x < p2.x` and `p1_y <= p2_y`.

### Answers

| Part 1 | Part 2 |
| --- | --- |
| 400 | 2228 |

### Performance

| Parse | Part 1 | Part 2 |
| --- | --- | --- |
| 8ms | 32s | 60ms |

## Day 4: Perilous Pier

The input is a list of partial barcodes. Conveniently, the scheme the elves use to generate them results in k-periodic strings. To reconstruct the barcodes, we therefore need only find the size of the period `k` (our task).

Given a minimum `k` of `1`, for increasing values of `k` transpose the barcode in intervals of `k` and determine if the resulting sequences are valid. Recurse until a value of `k` where all such sequences are valid.

For part 1, find `k` for each barcode and sum.

For part 2, concatenate all barcodes together and find `k` for the resulting ~~mega-barcode~~ string.

### Answers

| Part 1 | Part 2 |
| --- | --- |
| 7936 | 1532 |

### Performance

| Parse | Part 1 | Part 2 |
| --- | --- | --- |
| 1ms | 10ms | 9ms |

## Day 5: Rhythmic Factory

The input is a list of buttons on a _fancy microwave_. When pressed, each button alters the number displayed on the screen—for example by dividing it, multiplying it, or converting it to octal. For part 1, our goal is to determine the sum of all values that could be displayed by a sequence of up to 3 button presses. For part 2, our goal is as part 1 except we consider an unbounded sequence of presses.

_Fancy microwaves_ are only able to display up to 4 digits. As a result, we know that there are at most 10000 values that can be displayed (0 through 9999). Given an initial set `S = {0}`, determine the set of _novel_ states `T` reachable by pressing all buttons for each state `s ∈ S`. Recurse on `T` for up to `k` iterations until no new states emerge, then return the union of all discovered sets.

### Answers

| Part 1 | Part 2 |
| --- | --- |
| 27797 | 37974037 |

### Performance

| Parse | Part 1 | Part 2 |
| --- | --- | --- |
| 2ms | 6ms | 57ms |

## Day 6: Obscure Airfield

Our input is a grid of lights represented as a directed cyclic graph, where vertices are the light number. As an optimisation, we first normalise the graph into its undirected representation.

For part 1, we must find the light at the centre of the grid. Run breadth-first search on each vertex to determine the longest shortest-path to any other vertex (the "eccentricity"). The solution is the light with the lowest eccentricity.

For part 2, we are given the coordinates of the first three lights and tasked with finding the coordinates of light #2026. As the graph is cyclic and complete, the graph-distance between two vertices is also the Manhattan distance between their coordinates. We also know that the width and height of the grid are the square root of the number of lights. Find the lights of degree 2, determine the set of potential coordinates for each by trilaterating with the first three lights, then determine which four candidates are correct based on their distance from one another (for a given light in the set, two others will have the distance `width - 1` and the third will have distance `(width - 1) * 2`). Finally, determine the Manhattan distance between light #2026 and the four corners, and combine those distances with the coordinates to find the coordinates of light #2026 and our solution.

### Answers

| Part 1 | Part 2 |
| --- | --- |
| 1487 | (42, 55) |

### Performance

| Parse | Part 1 | Part 2 |
| --- | --- | --- |
| 18ms | 6s | 123ms |

## Day 7: Lava Flows

The input is a list of clues as to the locations of various points on a map. For part 1, we must find the point marked `SHOVEL`, and for part 2 we must find the point marked `X`.

Interpret the list as a system of equations and solve simultaneously.

Part 2 requires understanding university-level mathematical concepts that regrettably weren't covered during my CS degree. I didn't particularly fancy sitting down to study singular value decomposition and psuedoinverses. Whilst I do understand how to solve up to 3x3 simultaneous equations, I don't understand how to do it for the NxM general case. My broad policy is that I use my own home-grown grey matter for anything requiring thinking before I consider turning to AI. However, on this occasion, I did eventually use `Gemini 4 Hydrogen` to get a cursory understanding of how this would be put together so I could use MathNet to reach the solution. If it's any consolation, it was incredibly unsatisfying.

### Answers

| Part 1 | Part 2 |
| --- | --- |
| (14477,11722) | (15654,19830) |

### Performance

| Parse | Part 1 | Part 2 |
| --- | --- | --- |
| 2ms | 2s | 2s |

## Day 8: Word Pass

The input is a seed value, an offset at which a password appears, and the length of that password. Our task is to find the password by extending the seed to a sufficient length according to the rules given. The rules describe an arithmetic series. Therefore, to find character `c` at a given position `p` where `p > seed_length`, we can work backwards to find the source position. We do this for each character starting at `offset` for `length` and reconstruct a string.

For part 1, return the password at the given position.

For part 2, return the password at the given position offset by `100000000000000`.

### Answers

| Part 1 | Part 2 |
| --- | --- |
| hrjmnmnfhrjdsnfm | dsnfjrhjdsnfhrmj |

### Performance

| Parse | Part 1 | Part 2 |
| --- | --- | --- |
| <1ms |  <1ms| <1ms |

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
