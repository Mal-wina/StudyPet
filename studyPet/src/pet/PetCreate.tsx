import './pet.css'

function PetCreate(){

return(
    <>
<link rel="stylesheet" href="~/css/pet.css" asp-append-version="true" />
<section className="pet-page">
    <section className="pet-card">
        <h1>Create Pet</h1>
        <form asp-action="Create" method="post">
            <div asp-validation-summary="ModelOnly" className="text-danger"></div>
            
            <div className="pet-selection">
                <label className="pet-choice">
                    <input asp-for="Type" type="radio" value="Owl" />
                    <img src="/images/Owl.png" className="pet-picture" alt="Owl" />
                </label>
        
                <label className="pet-choice">
                    <input asp-for="Type" type="radio" value="Wolf" />
                    <img src="/images/Wolf.png" className="pet-picture" alt="Wolf" />
                </label>
                
                <label className="pet-choice">
                    <input asp-for="Type" type="radio" value="Bunny" />
                    <img src="/images/Bunny.png" className="pet-picture" alt="Bunny" />
                </label>

                <label className="pet-choice">
                    <input asp-for="Type" type="radio" value="Fox" />
                    <img src="/images/Fox.png" className="pet-picture" alt="Fox" />
                </label>

            </div>
            <span asp-validation-for="Type" className="text-danger"></span>

        
            <div className="form-group">
                <label asp-for="Name">Name your pet</label>
                <input asp-for="Name" placeholder="Enter a name" />
                <span asp-validation-for="Name" className="text-danger"></span>
            </div>

            <button type="submit" className="all-buttons">Create Pet</button>
        </form>
    </section>
</section>
</>
)
};

export default PetCreate;