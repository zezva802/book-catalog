#!/usr/bin/env bash
# Seeds a fresh database through the API: authors, books (incl. co-authored and anonymous),
# copies, users and one active loan.
# Usage: start the API, then:
#   ./scripts/seed.sh                              # dotnet run      → http://localhost:5155
#   BASE=http://localhost:8080 ./scripts/seed.sh   # docker compose  → http://localhost:8080
# Requires: curl, jq. Meant for an empty database (emails are unique, so a rerun stops at users).
set -euo pipefail

BASE="${BASE:-http://localhost:5155}"

# POST JSON, fail on any non-2xx response, print the new resource's id
create() {
  curl -sf -X POST "$BASE$1" -H "Content-Type: application/json" -d "${2:-}" | jq -r '.id'
}

echo "Seeding $BASE ..."

# --- authors ---
herbert=$(create /api/authors '{"name":"Frank Herbert"}')
pratchett=$(create /api/authors '{"name":"Terry Pratchett"}')
gaiman=$(create /api/authors '{"name":"Neil Gaiman"}')
homer=$(create /api/authors '{"name":"Homer"}')
rustaveli=$(create /api/authors '{"name":"Shota Rustaveli"}')
tolkien=$(create /api/authors '{"name":"J.R.R. Tolkien"}')

# --- books ---
dune=$(create /api/books "{\"title\":\"Dune\",\"authorIds\":[$herbert],\"year\":1965}")
create /api/books "{\"title\":\"Dune Messiah\",\"authorIds\":[$herbert],\"year\":1969}" > /dev/null
# co-authored; order matters (Pratchett first)
good_omens=$(create /api/books "{\"title\":\"Good Omens\",\"authorIds\":[$pratchett,$gaiman],\"year\":1990}")
# BCE year
create /api/books "{\"title\":\"The Odyssey\",\"authorIds\":[$homer],\"year\":-700}" > /dev/null
# anonymous: zero authors (D4)
create /api/books '{"title":"The Epic of Gilgamesh","year":-2100}' > /dev/null
# no authors, no year
create /api/books '{"title":"One Thousand and One Nights"}' > /dev/null
vepkhistkaosani=$(create /api/books "{\"title\":\"Vepkhistkaosani\",\"authorIds\":[$rustaveli],\"year\":1200}")
create /api/books "{\"title\":\"The Hobbit\",\"authorIds\":[$tolkien],\"year\":1937}" > /dev/null

# --- copies (no body) ---
dune_copy=$(create "/api/books/$dune/copies")
create "/api/books/$dune/copies" > /dev/null
create "/api/books/$good_omens/copies" > /dev/null
create "/api/books/$vepkhistkaosani/copies" > /dev/null

# --- users ---
nino=$(create /api/users '{"name":"Nino","email":"nino@example.com"}')
create /api/users '{"name":"Giorgi","email":"giorgi@example.com"}' > /dev/null

# --- one active loan: Nino has a copy of Dune ---
create /api/loans "{\"copyId\":$dune_copy,\"userId\":$nino}" > /dev/null

echo "Done."