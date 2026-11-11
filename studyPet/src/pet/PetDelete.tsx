import './pet.css'

function PetDelete(){

return(
<section className="pet-page">

    <div className="pet-card">
        <h1>Delete Pet</h1>
        <img src="/images/@(Model.PetType).png" className="pet-picture" alt="Owl" />

        <h2>@Model.Name</h2>

        <p>Are you sure you want to delete your pet?</p>

        <form asp-action="DeleteConfirmed"
        asp-route-id="@Model.Id"
        method="post">
            <button type="submit" className="all-buttons">Yes, I'm sure</button>

            <a asp-controller="Pet"
            asp-action="Details"
            asp-route-id="@Model.Id"
            className="all-buttons">
            Cancel 
            </a>
        </form>

    </div>
</section>
)
};

export default PetDelete;