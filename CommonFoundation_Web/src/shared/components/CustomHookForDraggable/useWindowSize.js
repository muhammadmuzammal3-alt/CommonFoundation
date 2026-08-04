import { useLayoutEffect, useState } from "react";

export function useWindowSize() {
  const [size, setSize] = useState([0, 0]);
  useLayoutEffect(() => {
    function updateSize() {
      setSize([window.innerWidth, window.innerHeight]);
    }
    window.addEventListener("resize", updateSize);
    updateSize();
    return () => window.removeEventListener("resize", updateSize);
  }, []);
  return size;
}

export function getDraggableBounds(className = ".handle", top) {
  let value;
  const rect = document.querySelector(className).getBoundingClientRect();
  if (className === ".toolbar") value = window.innerWidth * 0.6;
  else value = window.innerWidth * 0.66;
  return {
    left: -value,
    right: value,
    top: top ? -top : -rect.y,
    bottom: window.innerHeight,
  };
}
