export const PetType = {
    Owl: 0,
    Fox: 1,
    Bunny: 2,
    Wolf: 3
} as const;

export type PetType = typeof PetType[keyof typeof PetType];

export interface Pet {
    id: number;
    name: string;
    weightGrams: number;
    petType: PetType;
}