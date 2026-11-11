import './pet.css'

function PetEdit(){
    return(
        <section className="pet-page">
    

    <div className="pet-card">
        <h1>Edit your pet</h1>
        <img src="/images/@(Model.PetType).png" className="pet-picture" alt="Owl" />
        <h2>Owl</h2>
    

        <form asp-action="Edit" method="post">
            <div asp-validation-summary="ModelOnly" className="text-danger"></div>

            <input type="hidden" asp-for="Id" />
            <div className="form-group">
                <label asp-for="Name">Pet name</label>
                <input asp-for="Name" />
                <span asp-validation-for="Name"></span>
            </div>

            <button type="submit" className="all-buttons">
                Save Changes
            </button>
        </form>
    </div>
</section>

    )
};

export default PetEdit;

