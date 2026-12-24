const API_URL = "https://api.nhtsa.gov/recalls/recallsByVehicle";

const form = document.querySelector("#search-form");
const panel = document.querySelector("#panel");
const result = document.querySelector("#result");
const lamps = [...document.querySelectorAll("#lamps li")];
const empty = document.querySelector("#empty");
const list = document.querySelector("#recalls");
const template = document.querySelector("#recall-template");

let currentSearch;

async function search() {
  form.make.value = form.make.value.trim();
  form.model.value = form.model.value.trim();
  if (!form.reportValidity()) return;

  // Cancel the previous search so a slow answer can't replace a newer one.
  currentSearch?.abort();
  currentSearch = new AbortController();

  const vehicle = `${form.year.value} ${form.make.value} ${form.model.value}`;
  showRecalls([]);
  empty.hidden = true;
  result.textContent = `Checking ${vehicle}`;
  panel.classList.add("checking");

  try {
    const query = new URLSearchParams({
      make: form.make.value,
      model: form.model.value,
      modelYear: form.year.value,
    });
    const response = await fetch(`${API_URL}?${query}`, { signal: currentSearch.signal });
    // The status code is not checked because the API returns 400 when there are no recalls (issue #1).
    const { results } = await response.json();

    showRecalls(results);
    empty.hidden = results.length > 0;
    if (results.length === 0) result.textContent = `No recalls found for ${vehicle}`;
    else if (results.length === 1) result.textContent = `1 recall for ${vehicle}`;
    else result.textContent = `${results.length} recalls for ${vehicle}`;
  } catch (error) {
    if (error.name === "AbortError") return;
    result.textContent = "The recall service did not respond. Try again in a minute.";
  }
  panel.classList.remove("checking");
}

function showRecalls(recalls) {
  for (const lamp of lamps) {
    const matches = recalls.filter((recall) => findLamp(recall) === lamp);
    lamp.querySelector("b").textContent = matches.length || "";
    lamp.classList.toggle("on", matches.length > 0);
    lamp.classList.toggle("urgent", matches.some((recall) => recall.parkIt || recall.parkOutSide));
  }

  const newestFirst = [...recalls].sort((a, b) => getDate(b) - getDate(a));
  list.replaceChildren(...newestFirst.map(createRecall));
}

function findLamp(recall) {
  return lamps.find((lamp) => recall.Component.includes(lamp.dataset.keyword));
}

// The API writes dates as day/month/year.
function getDate(recall) {
  const [day, month, year] = recall.ReportReceivedDate.split("/");
  return new Date(year, month - 1, day);
}

function createRecall(recall) {
  const item = template.content.cloneNode(true);
  const advice = [];
  if (recall.parkIt) advice.push("Do not drive");
  if (recall.parkOutSide) advice.push("Park outside");

  item.querySelector("time").textContent = getDate(recall).toLocaleDateString("en-US", { dateStyle: "medium" });
  item.querySelector(".campaign").textContent = recall.NHTSACampaignNumber;
  item.querySelector("h2").textContent = toSentence(recall.Component);
  item.querySelector(".advice").textContent = advice.join(", ");
  item.querySelector(".advice").hidden = advice.length === 0;
  item.querySelector(".summary").textContent = recall.Summary;
  item.querySelector(".consequence").textContent = recall.Consequence;
  item.querySelector(".remedy").textContent = recall.Remedy;
  return item;
}

// "AIR BAGS:FRONTAL" becomes "Air bags, frontal".
function toSentence(component) {
  const text = component.toLowerCase().replace(/ *: */g, ", ");
  return text[0].toUpperCase() + text.slice(1);
}

form.addEventListener("submit", (event) => {
  event.preventDefault();
  search();
});

for (const example of document.querySelectorAll(".examples button")) {
  example.addEventListener("click", () => {
    form.year.value = example.dataset.year;
    form.make.value = example.dataset.make;
    form.model.value = example.dataset.model;
    search();
  });
}

search();
