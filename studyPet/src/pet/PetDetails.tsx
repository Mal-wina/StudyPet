import './pet.css'
import { Link } from 'react-router-dom';
import { useState, useEffect } from 'react';
import { getCurrentPet, petTypeName } from './PetService';
import { type PetDto } from '../types/pet';
import { Navigate } from 'react-router-dom';



function PetDetails(){

    const [pet, setPet] = useState<PetDto | null>(null);
    const [error, setError] = useState<string | null>(null);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
    getCurrentPet()
    .then((data) => setPet(data))
    .catch((err) => setError(err instanceof Error ? err.message : 'Something went wrong'))
    .finally(() => setLoading(false));
}, []);

    if (loading) return <p>Loading...</p>;
    if (error) return <p className="text-danger">{error}</p>;
    if (!pet) return <Navigate to="/pet/create" replace />;

    return(
<section className="pet-page">
   
    
    <div className="pet-card"> 
        <h1>Your Pet</h1>
        <img src={`/images/${petTypeName(pet.petType)}.png`} className="profile-pet-picture" alt="Owl" />

        <h2>{pet.name}</h2>

        <p>{pet.weightGrams} grams</p>
        

        <p>Type: {pet.petType} </p>

        <div className="pet-options">

            <Link to="/pet/edit" className='all-buttons'>
            Edit Pet
            </Link>
           
            <Link to="/pet/Delete" className='all-buttons'>
            Delete Pet
            </Link>
        </div>
    </div>
</section>
    )
};

export default PetDetails;