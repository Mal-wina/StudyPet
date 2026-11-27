import './pet.css'
import { Link, useNavigate } from 'react-router-dom';
import { useState, useEffect } from 'react';
import { getCurrentPet, deletePet, petTypeName } from './PetService';
import { type PetDto } from '../types/pet';


function PetDelete(){
    const [pet, setPet] = useState<PetDto | null>(null);
    const [error, setError] = useState<string | null>(null);
    const [loading, setLoading] = useState(false);
    const navigate = useNavigate();

    useEffect(() => {
        getCurrentPet()
        .then((data) => setPet(data))
        .catch((err) => setError(err instanceof Error ? err.message : 'Something went wrong'))
        .finally(() => setLoading(false));
    }, []);

    if (loading) return <p>Loading...</p>;
    if (error) return <p className="text-danger">{error}</p>;
    if (!pet) return <p>You don't have a pet to delete</p>;

    const handleSubmit: React.ComponentProps<'form'>['onSubmit'] = async (e) => {
    e.preventDefault(); 
    
    setLoading(true);
    setError(null);

    try {
        await deletePet(pet.id);
        navigate('/');
    } catch (err) {
        setError(err instanceof Error ? err.message : 'Something went wrong.');
    } finally {
        setLoading(false);
    }
}

return(
<section className="pet-page">

    <div className="pet-card">
        <h1>Delete Pet</h1>
        <img src={`/images/${petTypeName(pet.petType)}.png`} className="pet-picture" alt={`${petTypeName(pet.petType)}`} />

        <h2>{pet?.name}</h2>

        <p>Are you sure you want to delete your pet?</p>

        <form onSubmit={handleSubmit}
        method="post">
            <button type="submit" className="all-buttons">Yes, I'm sure</button>

            <Link to="/pet" className="all-buttons">
            Cancel
            </Link>
        </form>

    </div>
</section>
)
};


export default PetDelete;