// wwwroot/js/viewing.js

document.addEventListener("DOMContentLoaded", function () {
    // ========================
    // SUBSCRIBE / UNSUBSCRIBE
    // ========================
    const subscribeSection = document.getElementById("subscribeSection");
    if (subscribeSection) {
        subscribeSection.addEventListener("click", async function (e) {
            if (!e.target.classList.contains("subscribe-btn")) return;

            const btn = e.target;
            const userId = btn.getAttribute("data-user-id");
            const action = btn.getAttribute("data-action");

            try {
                let response = await fetch(`/Profile/${action}`, {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json",
                        "RequestVerificationToken":
                            document.querySelector("input[name='__RequestVerificationToken']")?.value || ""
                    },
                    body: JSON.stringify({ userId })
                });

                if (response.ok) {
                    if (action === "subscribe") {
                        btn.textContent = "Unsubscribe";
                        btn.setAttribute("data-action", "unsubscribe");
                    } else {
                        btn.textContent = "Subscribe";
                        btn.setAttribute("data-action", "subscribe");
                    }
                } else {
                    let error = await response.text();
                    alert("Error: " + error);
                }
            } catch (err) {
                console.error(err);
                alert("Something went wrong.");
            }
        });
    }

    // ========================
    // LIKE / DISLIKE
    // ========================
    const likeBtn = document.querySelector(".like-btn");
    if (likeBtn) {
        likeBtn.addEventListener("click", async function () {
            const videoId = likeBtn.getAttribute("data-video-id");

            try {
                let response = await fetch("/Like/Like?videoId=" + videoId, {
                    method: "POST",
                    headers: {
                        "RequestVerificationToken":
                            document.querySelector("input[name='__RequestVerificationToken']")?.value || ""
                    }
                });

                let result = await response.json();

                if (result.success) {
                    const likeCountSpan = `<span id="likeCount">${result.likeCount}</span>`;

                    if (result.isLiked) {
                        likeBtn.innerHTML = `👎 Dislike (${likeCountSpan})`;
                        likeBtn.classList.remove("btn-outline-primary");
                        likeBtn.classList.add("btn-primary");
                    } else {
                        likeBtn.innerHTML = `👍 Like (${likeCountSpan})`;
                        likeBtn.classList.remove("btn-primary");
                        likeBtn.classList.add("btn-outline-primary");
                    }
                } else {
                    alert("Error: " + result.message);
                }
            } catch (err) {
                console.error(err);
                alert("Something went wrong.");
            }
        });
    }

    // ========================
    // COMMENTS
    // ========================
    const commentForm = document.getElementById("commentForm");
    const commentsList = document.getElementById("commentsList");
    const commentCountSpan = document.getElementById("commentCount");

    if (commentForm && commentsList && commentCountSpan) {
        // CREATE COMMENT (AJAX)
        commentForm.addEventListener("submit", async function (e) {
            e.preventDefault();

            const formData = new FormData(commentForm);

            try {
                let response = await fetch("/Comment/Create", {
                    method: "POST",
                    headers: {
                        "RequestVerificationToken":
                            document.querySelector("input[name='__RequestVerificationToken']")?.value || ""
                    },
                    body: formData
                });

                let result = await response.json();
                if (result.success) {
                    const c = result.comment;
                    const newCommentHtml = `
                        <div class="comment mb-3 d-flex" data-comment-id="${c.id}">
                            <a href="/Profile/Index?userId=${c.user.id}">
                                <img src="/images/${c.user.profilePictureUrl || "default.png"}"
                                     class="rounded-circle me-2" width="40" height="40" style="object-fit:cover;" />
                            </a>
                            <div>
                                <a href="/Profile/Index?userId=${c.user.id}"
                                   class="fw-bold text-dark text-decoration-none">${c.user.name}</a>
                                <span class="text-muted">@${c.user.userName}</span>
                                <p class="mb-1">${c.content}</p>
                                <small class="text-muted">${new Date(c.createdAt).toLocaleString()}</small>
                                <button class="btn btn-sm btn-danger delete-comment-btn mt-1"
                                        data-comment-id="${c.id}">Delete</button>
                            </div>
                        </div>
                    `;

                    commentsList.insertAdjacentHTML("afterbegin", newCommentHtml);

                    // clear textarea
                    commentForm.querySelector("textarea").value = "";

                    // update count
                    commentCountSpan.textContent = parseInt(commentCountSpan.textContent) + 1;
                } else {
                    alert("Error: " + result.message);
                }
            } catch (err) {
                console.error(err);
                alert("Something went wrong.");
            }
        });

        // DELETE COMMENT (AJAX, event delegation)
        commentsList.addEventListener("click", async function (e) {
            if (!e.target.classList.contains("delete-comment-btn")) return;

            const commentId = e.target.getAttribute("data-comment-id");

            if (!confirm("Are you sure you want to delete this comment?")) return;

            try {
                let response = await fetch("/Comment/Delete?commentId=" + commentId, {
                    method: "DELETE",
                    headers: {
                        "RequestVerificationToken":
                            document.querySelector("input[name='__RequestVerificationToken']")?.value || ""
                    }
                });

                let result = await response.json();
                if (result.success) {
                    document.querySelector(`[data-comment-id="${commentId}"]`).remove();
                    commentCountSpan.textContent = parseInt(commentCountSpan.textContent) - 1;
                } else {
                    alert("Error: " + result.message);
                }
            } catch (err) {
                console.error(err);
                alert("Something went wrong.");
            }
        });
    }
});
