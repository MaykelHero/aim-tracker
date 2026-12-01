// Animates the progress bars: they start empty and grow to the value in data-percent.
document.addEventListener("DOMContentLoaded", function () {
  var bars = document.querySelectorAll(".aim-bar-fill[data-percent]");
  bars.forEach(function (bar) {
    var target = bar.getAttribute("data-percent");
    bar.style.width = "0%";
    window.requestAnimationFrame(function () {
      window.requestAnimationFrame(function () {
        bar.style.width = target + "%";
      });
    });
  });
});
