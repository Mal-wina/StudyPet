export const PetType = {
    Owl: 0,
    Fox: 1,
    Bunny: 2,
    Wolf: 3
} as const;

export type PetType = typeof PetType[keyof typeof PetType];

export interface PetDto {
    id: number; //Is this petId or
    name: string;
    weightGrams: number;
    petType: PetType;
}


//CreatePet is also for a pet object but it only includes the attributes that are relevent for the user to determine during creation
export interface CreatePetDto {
    name: string;
    petType: PetType;
}

export interface UpdatePetDto {
    name: string;
}