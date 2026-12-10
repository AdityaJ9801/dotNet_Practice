console.log("script.js is connected!");

let body = document.querySelector("body");
let heading = document.querySelector("#demo");
let button = document.querySelector("#changeBtn");
let btn = document.getElementById("mybtn");
let msg = document.querySelector("#msg");
let input = document.querySelector("#userInput");
let count = document.querySelector("#count");

heading.textContent = "Hello JavaScript queryselector";
body.style.backgroundColor = "lightblue";

input.addEventListener("keyup", function() {
  count.textContent = input.value.length;

  if (input.value.trim() !== "") {
    msg.textContent = "";
  }
});

button.addEventListener("click", function() {
  let username = input.value.trim();

  if (username === "") {
    msg.textContent = "Error: Username cannot be empty!";
    msg.style.color = "red";
  } else {
    msg.textContent = "";
    heading.textContent = username;
    heading.style.color = "green";
    heading.style.fontSize = "40px";
  }
});

btn.onclick = function() {
  msg.style.color = "black";
  msg.textContent = "Button clicked!";
};