/* ==========================================================
   main.js - Common site functions (Premium Navbar)
   ========================================================== */


function renderNav(activePage = "") {

    const header = document.getElementById("site-header");

    if (!header) return;


    const loggedIn = isLoggedIn();
    const user = getCurrentUser ? getCurrentUser() : null;


    header.innerHTML = `

    <nav class="navbar">


        <a href="index.html" class="nav-brand">
            🎬 REEL TALK
        </a>



        <div class="nav-links">


            <a class="${activePage === "movies" ? "active" : ""}"
               href="index.html">
                Movies
            </a>



            ${loggedIn

            ?

            `

                <a class="${activePage === "profile" ? "active" : ""}"
                   href="profile.html">
                    👤 ${user?.fullName || "Profile"}
                </a>


                ${isAdmin && isAdmin()

                ?

                `
                    <a href="add-movie.html">
                        ➕ Add Movie
                    </a>
                    `

                :

                ""

            }



                <button 
                id="logout-btn"
                class="btn btn-primary">

                    Logout

                </button>


                `

            :

            `

                <a class="${activePage === "login" ? "active" : ""}"
                   href="login.html">
                    Login
                </a>



                <a class="${activePage === "register" ? "active" : ""}"
                   href="register.html">
                    Register
                </a>

                `

        }


        </div>


    </nav>

    `;



    const logoutBtn =
        document.getElementById("logout-btn");



    if (logoutBtn) {

        logoutBtn.addEventListener(
            "click",
            () => {

                clearSession();

                window.location.href =
                    "login.html";

            }
        );

    }

}





/* ===============================
   Escape HTML Security
================================ */


function escapeHtml(text) {

    if (!text) return "";


    return text
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll('"', "&quot;")
        .replaceAll("'", "&#039;");

}





/* ===============================
   Date Formatter
================================ */


function formatDate(date) {

    if (!date)
        return "";


    return new Date(date)
        .toLocaleDateString();

}
const themeBtn = document.getElementById("themeBtn");


if (themeBtn) {

    themeBtn.onclick = () => {


        document.body.classList.toggle("light");


        themeBtn.innerHTML =
            document.body.classList.contains("light")
                ? "☀️"
                : "🌙";


    }

}