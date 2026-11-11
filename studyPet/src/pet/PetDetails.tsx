import './pet.css'
import { Link } from 'react-router-dom';

function PetDetails(){
    return(
<section className="pet-page">
   
    
    <div className="pet-card"> 
        <h1>Your Pet</h1>
        <img src="/images/Wolf.png" className="profile-pet-picture" alt="Owl" />

        <h2>Terry</h2>

        <p>Weight: 50 KG</p>

        <p>Type: Fox</p>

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