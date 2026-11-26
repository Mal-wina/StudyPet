import './pet.css'
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { createPet } from './PetService';
import { PetType } from '../types/pet' 

const PET_OPTIONS = Object.entries(PetType) as [keyof typeof PetType, PetType][];

function PetCreate(){
    const [name, setName] = useState('');
    const [petType, setPetType] = useState<PetType | ''>('');
    const [error, setError] = useState<string | null>(null);
    const [loading, setLoading] = useState(false);
    const navigate = useNavigate();

    const handleSubmit: React.ComponentProps<'form'>['onSubmit'] = async (e) => {
    e.preventDefault(); 

    if (petType === '') return setError('Choose a pet.');
    if (!name.trim()) return setError('Give your pet a name.');

    setLoading(true);
    setError(null);

    try {
        await createPet({name, petType});
        navigate('/pet');
    } catch (err) {
        setError(err instanceof Error ? err.message : 'Something went wrong.');
    } finally {
        setLoading(false);
    }
};

return(
    <section className="pet-page">
      <section className="pet-card">
        <h1>Create Pet</h1>
        <form onSubmit={handleSubmit}>
          {error && <div className="text-danger">{error}</div>}

          <div className="pet-selection">
            {PET_OPTIONS.map(([petName, value]) => (
              <label key={value} className="pet-choice">
                <input
                  type="radio"
                  name="petType"
                  value={value}
                  checked={petType === value}
                  onChange={() => setPetType(value)}
                />
                <img src={`/images/${petName}.png`} className="pet-picture" alt={petName} />
              </label>
            ))}
          </div>

          <div className="form-group">
            <label htmlFor="name">Name your pet</label>
            <input
              id="name"
              value={name}
              onChange={(e) => setName(e.target.value)}
              placeholder="Enter a name"
            />
          </div>

          <button type="submit" className="all-buttons" disabled={loading}>
            {loading ? 'Creating...' : 'Create Pet'}
          </button>
        </form>
      </section>
    </section>
  );
}


export default PetCreate;