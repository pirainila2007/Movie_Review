/* ==========================================================================
   movies.js — one file, one init function per page. Each page's inline
   <script> just calls the matching initXxxPage() once the DOM is ready.
   ========================================================================== */

function qs(name) {
    return new URLSearchParams(window.location.search).get(name);
}

function showAlert(el, message, type = "error") {
    if (!el) return;
    el.textContent = message;
    el.className = `alert show alert-${type}`;
}

function posterInitials(title) {
    return (title || "?")
        .split(" ")
        .map((w) => w[0])
        .join("")
        .slice(0, 3)
        .toUpperCase();
}

/* ==========================================================================
   LOGIN PAGE
   ========================================================================== */
function initLoginPage() {
    renderNav("login");
    if (isLoggedIn()) { window.location.href = "index.html"; return; }

    const form = document.getElementById("login-form");
    const alertBox = document.getElementById("login-alert");
    const submitBtn = document.getElementById("login-submit");

    form.addEventListener("submit", async (e) => {
        e.preventDefault();
        alertBox.className = "alert";
        submitBtn.disabled = true;
        submitBtn.textContent = "Logging in…";

        try {
            await loginUser({
                email: form.email.value.trim(),
                password: form.password.value,
            });
            const redirect = qs("redirect");
            window.location.href = redirect ? decodeURIComponent(redirect) : "index.html";
        } catch (err) {
            showAlert(alertBox, err.message || "Login failed.");
            submitBtn.disabled = false;
            submitBtn.textContent = "Log in";
        }
    });
}

/* ==========================================================================
   REGISTER PAGE
   ========================================================================== */
function initRegisterPage() {
    renderNav("register");
    if (isLoggedIn()) { window.location.href = "index.html"; return; }

    const form = document.getElementById("register-form");
    const alertBox = document.getElementById("register-alert");
    const submitBtn = document.getElementById("register-submit");

    form.addEventListener("submit", async (e) => {
        e.preventDefault();
        alertBox.className = "alert";

        if (form.password.value.length < 6) {
            showAlert(alertBox, "Password should be at least 6 characters.");
            return;
        }
        if (form.password.value !== form.confirmPassword.value) {
            showAlert(alertBox, "Passwords don't match.");
            return;
        }

        submitBtn.disabled = true;
        submitBtn.textContent = "Creating account…";

        try {
            await registerUser({
                fullName: form.fullName.value.trim(),
                email: form.email.value.trim(),
                password: form.password.value,
            });
            showAlert(alertBox, "Account created! Redirecting to login…", "success");
            setTimeout(() => (window.location.href = "login.html"), 1200);
        } catch (err) {
            showAlert(alertBox, err.message || "Registration failed.");
            submitBtn.disabled = false;
            submitBtn.textContent = "Create account";
        }
    });
}

/* ==========================================================================
   HOME PAGE — movie grid with search / sort / min-rating / pagination
   ========================================================================== */
const HOME_PAGE_SIZE = 8;
let homeState = { page: 1, search: "", sort: "", minRating: "" };

function initHomePage() {
    renderNav("movies");

    const grid = document.getElementById("movie-grid");
    const searchInput = document.getElementById("search-input");
    const sortSelect = document.getElementById("sort-select");
    const minRatingSelect = document.getElementById("min-rating-select");
    const pagination = document.getElementById("pagination");
    const searchForm = document.getElementById("search-form");

    async function loadMovies() {
        grid.innerHTML = `<div class="loading-row"><div class="spinner"></div>Loading now-screening titles…</div>`;
        pagination.innerHTML = "";

        const params = new URLSearchParams({
            page: homeState.page,
            pageSize: HOME_PAGE_SIZE,
        });
        if (homeState.search) params.set("search", homeState.search);
        if (homeState.sort) params.set("sort", homeState.sort);
        if (homeState.minRating) params.set("minRating", homeState.minRating);

        try {
            const data = await api.get(`/movies/paged?${params.toString()}`);
            renderMovieGrid(grid, data.movies || []);
            renderPagination(pagination, data);
        } catch (err) {
            grid.innerHTML = `<div class="empty-state"><h3>Couldn't load movies</h3><p>${escapeHtml(err.message)}</p></div>`;
        }
    }

    function renderMovieGrid(container, movies) {

        if (!movies.length) {

            container.innerHTML = `
        <div class="empty-state">
            <h3>No movies found</h3>
            <p>Try a different search.</p>
        </div>`;

            return;
        }


        container.innerHTML = movies.map((m) => {


            const poster = m.posterUrl
                ?
                `<img src="${m.posterUrl}" 
                  alt="${escapeHtml(m.title)}"
                  class="movie-poster-img">`
                :
                `<div class="poster-fallback">
                ${escapeHtml(posterInitials(m.title))}
             </div>`;


            return `

        <a class="movie-card"
           href="movie.html?id=${m.id}">


            <div class="poster-wrapper">

                ${poster}


                <div class="rating-badge">

                    ⭐ ${Number(m.rating || 0).toFixed(1)}

                </div>


            </div>



            <div class="movie-card-body">


                <h3>
                    ${escapeHtml(m.title)}
                </h3>


                <p>
                    ${escapeHtml(
                m.description ||
                "No description available."
            )}
                </p>


            </div>


        </a>

        `;


        }).join("");

    }
    function renderPagination(container, data) {
        const totalPages = Math.max(1, Math.ceil(data.totalCount / data.pageSize));
        if (totalPages <= 1) return;
        container.innerHTML = `
      <button class="btn btn-ghost btn-sm" id="prev-page" ${data.page <= 1 ? "disabled" : ""}>&larr; Prev</button>
      <span>Page ${data.page} of ${totalPages}</span>
      <button class="btn btn-ghost btn-sm" id="next-page" ${data.page >= totalPages ? "disabled" : ""}>Next &rarr;</button>
    `;
        document.getElementById("prev-page")?.addEventListener("click", () => {
            homeState.page = Math.max(1, homeState.page - 1);
            loadMovies();
            window.scrollTo({ top: 0, behavior: "smooth" });
        });
        document.getElementById("next-page")?.addEventListener("click", () => {
            homeState.page = homeState.page + 1;
            loadMovies();
            window.scrollTo({ top: 0, behavior: "smooth" });
        });
    }

    searchForm.addEventListener("submit", (e) => {
        e.preventDefault();
        homeState.search = searchInput.value.trim();
        homeState.page = 1;
        loadMovies();
    });
    sortSelect.addEventListener("change", () => {
        homeState.sort = sortSelect.value;
        homeState.page = 1;
        loadMovies();
    });
    minRatingSelect.addEventListener("change", () => {
        homeState.minRating = minRatingSelect.value;
        homeState.page = 1;
        loadMovies();
    });

    loadMovies();
}

/* ==========================================================================
   MOVIE DETAIL PAGE
   ========================================================================== */
function initMovieDetailPage() {
    renderNav("movies");

    const movieId = Number(qs("id"));
    if (!movieId) {
        document.getElementById("movie-content").innerHTML =
            `<div class="empty-state"><h3>No movie specified</h3><p><a href="index.html">Back to all movies</a></p></div>`;
        return;
    }

    loadMovie(movieId);
    loadReviews(movieId);
    setupRatingWidget(movieId);
    setupReviewForm(movieId);
}

async function loadMovie(movieId) {

    const content = document.getElementById("movie-content");

    try {

        const movie = await api.get(`/movies/${movieId}`);


        document.title =
            `${movie.title} — REEL TALK`;



        document.getElementById("movie-title").textContent =
            movie.title;



        document.getElementById("movie-description").textContent =
            movie.description ||
            "No description available.";



        document.getElementById("movie-rating-num").textContent =
            Number(movie.rating || 0).toFixed(1);




        // Poster image support

        const posterBox =
            document.getElementById("movie-poster");


        if (movie.posterUrl) {

            posterBox.innerHTML = `

            <img 
            src="${movie.posterUrl}"
            alt="${escapeHtml(movie.title)}">

            `;

        }

        else {

            posterBox.textContent =
                posterInitials(movie.title);

        }




        // Admin actions

        const adminActions =
            document.getElementById("admin-actions");


        if (adminActions && isAdmin()) {


            adminActions.classList.remove("hidden");


            adminActions.innerHTML = `

            <a class="btn btn-primary"
            href="edit-movie.html?id=${movie.id}">
                ✏️ Edit
            </a>


            <button 
            class="btn btn-danger"
            id="delete-movie-btn">

                🗑 Delete

            </button>

            `;



            document
                .getElementById("delete-movie-btn")
                .addEventListener(
                    "click",
                    () => deleteMovie(movie.id, movie.title)
                );


        }


        content?.classList.remove("hidden");


    }

    catch (err) {

        console.log(err);


        content.innerHTML = `

        <div class="empty-state">

            <h3>
            Movie not found
            </h3>

            <p>
            ${escapeHtml(err.message)}
            </p>

        </div>

        `;

    }

}
async function deleteMovie(movieId, title) {
    if (!confirm(`Delete "${title}"? This can't be undone.`)) return;
    try {
        await api.delete(`/movies/${movieId}`, true);
        window.location.href = "index.html";
    } catch (err) {
        alert(err.message || "Couldn't delete this movie.");
    }
}

function setupRatingWidget(movieId) {
    const widget = document.getElementById("rate-widget");
    const status = document.getElementById("rate-status");
    if (!widget) return;

    if (!isLoggedIn()) {
        widget.innerHTML = `<p class="field-hint"><a href="login.html?redirect=${encodeURIComponent(location.pathname + location.search)}">Log in</a> to rate this movie.</p>`;
        return;
    }

    widget.innerHTML = Array.from({ length: 10 }, (_, i) => i + 1)
        .map((n) => `<button type="button" class="score-btn" data-score="${n}">${n}</button>`)
        .join("");

    widget.querySelectorAll(".score-btn").forEach((btn) => {
        btn.addEventListener("click", async () => {
            const score = Number(btn.dataset.score);
            widget.querySelectorAll(".score-btn").forEach((b) => b.classList.remove("selected"));
            btn.classList.add("selected");
            status.textContent = "Saving your rating…";
            try {
                const result = await api.post(`/movies/${movieId}/ratings`, { score }, true);
                status.textContent = `You rated this ${result.score}/10. New average: ${result.averageRating.toFixed(1)}.`;
                document.getElementById("movie-rating-num").textContent = result.averageRating.toFixed(1);
            } catch (err) {
                status.textContent = err.message || "Couldn't save your rating.";
            }
        });
    });
}

async function loadReviews(movieId) {
    const list = document.getElementById("reviews-list");
    list.innerHTML = `<div class="loading-row"><div class="spinner"></div>Loading reviews…</div>`;

    try {
        const reviews = await api.get(`/movies/${movieId}/reviews`);
        renderReviews(list, reviews, movieId);
    } catch (err) {
        list.innerHTML = `<div class="empty-state"><h3>Couldn't load reviews</h3><p>${escapeHtml(err.message)}</p></div>`;
    }
}

function renderReviews(list, reviews, movieId) {
    if (!reviews.length) {
        list.innerHTML = `<div class="empty-state"><h3>No reviews yet</h3><p>Be the first to say something about this one.</p></div>`;
        return;
    }
    const currentUser = getCurrentUser();

    list.innerHTML = reviews
        .map((r) => {
            const mine = currentUser && currentUser.id === r.userId;
            return `
      <div class="review-item" data-review-id="${r.id}">
        <div class="review-item-head">
          <span class="review-author">${escapeHtml(r.userName || "Moviegoer")}</span>
          ${mine ? `
            <div class="review-actions">
              <button class="btn btn-ghost btn-sm edit-review-btn" type="button">Edit</button>
              <button class="btn btn-danger btn-sm delete-review-btn" type="button">Delete</button>
            </div>` : ""}
        </div>
        <p class="review-text">${escapeHtml(r.content)}</p>
      </div>`;
        })
        .join("");

    if (!currentUser) return;

    list.querySelectorAll(".delete-review-btn").forEach((btn) => {
        btn.addEventListener("click", async (e) => {
            const item = e.target.closest(".review-item");
            const reviewId = item.dataset.reviewId;
            if (!confirm("Delete your review?")) return;
            try {
                await api.delete(`/reviews/${reviewId}`, true);
                loadReviews(movieId);
            } catch (err) {
                alert(err.message || "Couldn't delete the review.");
            }
        });
    });

    list.querySelectorAll(".edit-review-btn").forEach((btn) => {
        btn.addEventListener("click", (e) => {
            const item = e.target.closest(".review-item");
            const reviewId = item.dataset.reviewId;
            const textEl = item.querySelector(".review-text");
            const currentText = textEl.textContent;

            item.querySelector(".review-actions").classList.add("hidden");
            textEl.outerHTML = `
        <div class="field" style="margin: 10px 0 0;">
          <textarea class="edit-review-textarea">${escapeHtml(currentText)}</textarea>
          <div style="display:flex; gap:8px; margin-top:8px;">
            <button class="btn btn-primary btn-sm save-edit-btn" type="button">Save</button>
            <button class="btn btn-ghost btn-sm cancel-edit-btn" type="button">Cancel</button>
          </div>
        </div>`;

            item.querySelector(".cancel-edit-btn").addEventListener("click", () => loadReviews(movieId));
            item.querySelector(".save-edit-btn").addEventListener("click", async () => {
                const newContent = item.querySelector(".edit-review-textarea").value.trim();
                if (!newContent) return;
                try {
                    await api.patch(`/reviews/${reviewId}`, { content: newContent }, true);
                    loadReviews(movieId);
                } catch (err) {
                    alert(err.message || "Couldn't update the review.");
                }
            });
        });
    });
}

function setupReviewForm(movieId) {
    const wrap = document.getElementById("review-form-wrap");
    if (!wrap) return;

    if (!isLoggedIn()) {
        wrap.innerHTML = `<p class="field-hint"><a href="login.html?redirect=${encodeURIComponent(location.pathname + location.search)}">Log in</a> to write a review.</p>`;
        return;
    }

    wrap.innerHTML = `
    <form id="review-form">
      <div class="field">
        <label for="review-content">Your review</label>
        <textarea id="review-content" placeholder="What did you think?" required></textarea>
      </div>
      <div class="alert" id="review-alert"></div>
      <button class="btn btn-primary" type="submit">Post review</button>
    </form>
  `;

    document.getElementById("review-form").addEventListener("submit", async (e) => {
        e.preventDefault();
        const alertBox = document.getElementById("review-alert");
        const content = document.getElementById("review-content").value.trim();
        alertBox.className = "alert";

        try {
            await api.post("/reviews", { content, movieId }, true);
            document.getElementById("review-content").value = "";
            loadReviews(movieId);
        } catch (err) {
            showAlert(alertBox, err.message || "Couldn't post your review.");
        }
    });
}

/* ==========================================================================
   ADD MOVIE PAGE (admin only)
   ========================================================================== */
function initAddMoviePage() {
    renderNav("add-movie");
    if (!requireAdmin()) return;

    const form = document.getElementById("movie-form");
    const alertBox = document.getElementById("movie-form-alert");
    const submitBtn = document.getElementById("movie-form-submit");

    form.addEventListener("submit", async (e) => {
        e.preventDefault();
        alertBox.className = "alert";
        submitBtn.disabled = true;
        submitBtn.textContent = "Adding…";

        try {
            await api.post(
                "/movies",
                {
                    title: form.title.value.trim(),
                    description: form.description.value.trim(),
                    rating: Number(form.rating.value) || 0,
                },
                true
            );
            window.location.href = "index.html";
        } catch (err) {
            showAlert(alertBox, err.message || "Couldn't add this movie.");
            submitBtn.disabled = false;
            submitBtn.textContent = "Add movie";
        }
    });
}

/* ==========================================================================
   EDIT MOVIE PAGE (admin only)
   ========================================================================== */
function initEditMoviePage() {
    renderNav("");
    if (!requireAdmin()) return;

    const movieId = Number(qs("id"));
    const form = document.getElementById("movie-form");
    const alertBox = document.getElementById("movie-form-alert");
    const submitBtn = document.getElementById("movie-form-submit");
    const deleteBtn = document.getElementById("delete-movie-btn");

    if (!movieId) {
        form.innerHTML = `<div class="empty-state"><h3>No movie specified</h3><p><a href="index.html">Back to all movies</a></p></div>`;
        return;
    }

    (async () => {
        try {
            const movie = await api.get(`/movies/${movieId}`);
            form.title.value = movie.title;
            form.description.value = movie.description;
            form.rating.value = movie.rating;
        } catch (err) {
            showAlert(alertBox, err.message || "Couldn't load this movie.");
        }
    })();

    form.addEventListener("submit", async (e) => {
        e.preventDefault();
        alertBox.className = "alert";
        submitBtn.disabled = true;
        submitBtn.textContent = "Saving…";

        try {
            await api.put(
                `/movies/${movieId}`,
                {
                    title: form.title.value.trim(),
                    description: form.description.value.trim(),
                    rating: Number(form.rating.value) || 0,
                },
                true
            );
            window.location.href = `movie.html?id=${movieId}`;
        } catch (err) {
            showAlert(alertBox, err.message || "Couldn't save changes.");
            submitBtn.disabled = false;
            submitBtn.textContent = "Save changes";
        }
    });

    deleteBtn?.addEventListener("click", async () => {
        if (!confirm(`Delete "${form.title.value}"? This can't be undone.`)) return;
        try {
            await api.delete(`/movies/${movieId}`, true);
            window.location.href = "index.html";
        } catch (err) {
            alert(err.message || "Couldn't delete this movie.");
        }
    });
}