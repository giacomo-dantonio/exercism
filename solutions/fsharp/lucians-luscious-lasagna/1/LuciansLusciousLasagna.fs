module LuciansLusciousLasagna

let expectedMinutesInOven = 40

let remainingMinutesInOven t = max (expectedMinutesInOven - t) 0

let preparationTimeInMinutes layers = 2 * layers

let elapsedTimeInMinutes layers timeInOven = (preparationTimeInMinutes layers) + timeInOven