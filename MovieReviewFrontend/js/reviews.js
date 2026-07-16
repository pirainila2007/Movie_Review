// ===============================
// REVIEW FUNCTIONS
// ===============================


async function loadReviews(movieId) {


    const container =
        document.getElementById("reviews-list");


    if (!container) return;



    try {


        const response =
            await fetch(
                `${API_URL}/Reviews/movie/${movieId}`
            );



        const reviews =
            await response.json();



        renderReviews(reviews);



    }
    catch (error) {


        console.log(error);


        container.innerHTML =
            `
        <p>
            Failed to load reviews ❌
        </p>
        `;


    }



}






function renderReviews(reviews) {


    const container =
        document.getElementById("reviews-list");



    if (!reviews || reviews.length === 0) {


        container.innerHTML =
            `
<div class="review-card">

    <h3>
        No Reviews Yet 🎬
    </h3>

    <p>
        Be the first person to review this movie.
    </p>

</div>
`;

        return;

    }




    container.innerHTML = reviews.map(review =>

        `

<div class="review-card">


<div class="review-header">


<h3>

${review.userName ?? "Anonymous"}

</h3>



<div>

⭐ ${review.rating}/10

</div>



</div>




<p class="review-text">

${review.comment}

</p>



</div>


`

    ).join("");



}