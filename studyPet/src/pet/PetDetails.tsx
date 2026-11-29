import './pet.css'
import { Link } from 'react-router-dom';
import { useState, useEffect } from 'react';
import { getCurrentPet, petTypeName, feedPet } from './PetService';
import { type PetDto } from '../types/pet';
import { Navigate } from 'react-router-dom';



function PetDetails(){

    const [pet, setPet] = useState<PetDto | null>(null);
    const [error, setError] = useState<string | null>(null);
    const [loading, setLoading] = useState(true);
    const [feedError, setFeedError] = useState<string | null>(null);
    const [isFeeding, setIsFeeding] = useState(false);

    useEffect(() => {
    getCurrentPet()
    .then((data) => setPet(data))
    .catch((err) => setError(err instanceof Error ? err.message : 'Something went wrong'))
    .finally(() => setLoading(false));
}, []);

    {/* handle feed pet */}

    const handleFeed = async () => {
        if (!pet) return;

        setFeedError(null);
        setIsFeeding(true);

        try {
            await feedPet(pet.id);

            const updatePet = await getCurrentPet();
            setPet(updatePet);
        } catch (error) {
            setFeedError(
                error instanceof Error 
                ? error.message : "Something went wrong"
            );
        } finally {
            setIsFeeding(false);
        }
    };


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

            {feedError && (
                    <p className='text-danger'>
                        {feedError}
                    </p>
                )}

                <button type="button" className='all-buttons'
                    onClick={handleFeed} disabled={isFeeding}>
                        Feed {pet.name}
                </button>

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