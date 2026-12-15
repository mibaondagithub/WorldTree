/* A step is a link between two lesson sites, independent of camera or avatar speed.
   Each route uses the height trail plus either neighbouring bridges or earned gates. */
function routeFrom(fields, origin, portals) {
    const width = 8, n = fields.length * width;
    if (!Number.isInteger(origin) || origin < 0 || origin >= n) throw new RangeError("Start");
    const previous = new Int32Array(n).fill(-1);
    const kind = new Array(n);
    const depth = new Uint16Array(n);
    const queue = [origin];
    previous[origin] = origin;
    for (let cursor = 0; cursor < queue.length; cursor++) {
        const current = queue[cursor], height = current % width;
        const offer = (next, action) => {
            if (!Number.isInteger(next) || next < 0 || next >= n) throw new RangeError("Broken link");
            if (previous[next] !== -1) return;
            previous[next] = current;
            kind[next] = action;
            depth[next] = depth[current] + 1;
            queue.push(next);
        };
        if (portals) {
            const field = fields[Math.floor(current / width)];
            offer(field.lessons[height].destination * width + height, "gate");
        } else {
            offer((current + width) % n, "right");
            offer((current + n - width) % n, "left");
        }
        if (height < width - 1) offer(current + 1, "up");
        if (height > 0) offer(current - 1, "down");
    }
    if (queue.length !== n) throw new Error("Unreachable chapter");
    return {
        distance(to) {
            if (!Number.isInteger(to) || to < 0 || to >= n) throw new RangeError("Goal");
            return depth[to];
        },
        steps(to) {
            const result = new Array(this.distance(to));
            for (let k = result.length; k > 0; k--) {
                const start = previous[to];
                result[k - 1] = { start, to, move: kind[to] };
                to = start;
            }
            return result;
        }
    };
}
if (typeof module !== "undefined" && module.exports) module.exports = { routeFrom };
