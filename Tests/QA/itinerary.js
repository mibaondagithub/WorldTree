"use strict";
// Independent checks against the published content. Uses only Node's standard library.
const assert = require("node:assert/strict");
const fs = require("node:fs");
const path = require("node:path");
const { routeFrom } = require("../../Tools/itinerary.js");
const { fields } = JSON.parse(fs.readFileSync(path.join(__dirname, "../../Assets/Resources/Canopy.json"), "utf8"));
const count = fields.length * 8;
const link = current => fields[Math.floor(current / 8)].lessons[current % 8].destination * 8 + current % 8;
assert.equal(count, 336);
function verify(gates) {
    let longest = 0, journeys = 0;
    for (let a = 0; a < count; a++) {
        const plan = routeFrom(fields, a, gates);
        for (let b = 0; b < count; b++) {
            let here = a;
            for (const step of plan.steps(b)) {
                assert.equal(step.start, here);
                if (step.move === "gate") {
                    assert(gates);
                    assert.equal(step.to, link(here));
                } else if (["left", "right"].includes(step.move)) {
                    assert(!gates);
                    assert.equal(step.to, (here + count + (step.move === "left" ? -8 : 8)) % count);
                } else {
                    assert(["up","down"].includes(step.move));
                    assert.equal(Math.floor(step.to/8),Math.floor(here/8));
                    assert.equal(step.to, here + (step.move === "up" ? 1 : -1));
                }
                assert.equal(plan.distance(step.to), plan.distance(here) + 1);
                here = step.to;
            }
            assert.equal(here, b);
            if (a === b) assert.equal(plan.distance(b), 0);
            // Every possible outgoing edge must satisfy the shortest-path inequality.
            const next = gates ? [link(b)] : [(b+8)%count,(b+count-8)%count];
            if (b%8) next.push(b-1);
            if (b%8 < 7) next.push(b+1);
            for (const end of next) assert(plan.distance(end) <= plan.distance(b) + 1);
            if (!gates) {
                const delta = Math.abs(Math.floor(a/8)-Math.floor(b/8));
                assert.equal(plan.distance(b), Math.min(delta,42-delta) + Math.abs(a%8-b%8));
            }
            longest = Math.max(longest,plan.distance(b));
            if(a !== b) journeys++;
        }
    }
    assert.equal(journeys,112560);
    assert.equal(longest,gates ? 18 : 28);
    console.log(gates?"Height trail + gates":"Height trail + bridges",journeys,"ordered pairs, max",longest);
}
verify(false);
verify(true);
assert.deepEqual(routeFrom(fields,233,true).steps(225),[{start:233,to:225,move:"gate"}]);
assert.equal(routeFrom(fields,319,true).distance(15),1);
assert.equal(routeFrom(fields,0,false).steps(328)[0].move,"left");
assert.throws(()=>routeFrom(fields,-1,true),RangeError);
assert.throws(()=>routeFrom(fields,0,true).steps(336),RangeError);
assert.throws(()=>routeFrom([{lessons:fields[0].lessons}],0,true),RangeError);
