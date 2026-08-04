import React from "react";
import ReactDOM from "react-dom";
import App from "./container/App/App";
import { Provider } from "react-redux";
import { ToastContainer } from "react-toastify";
import "react-toastify/dist/ReactToastify.css";
import store from "./system/store";
import ErrorBoundary from "./shared/components/ErrorBoundary/ErrorBoundary";

ReactDOM.render(
  <React.Fragment>
    <ToastContainer />
    {/* Main Redux Store */}
    <Provider store={store}>
      <ErrorBoundary>
        <App />
      </ErrorBoundary>
    </Provider>
  </React.Fragment>,
  document.getElementById("root")
);

// If you want your app to work offline and load faster, you can change
// unregister() to register() below. Note this comes with some pitfalls.
// Learn more about service workers: https://bit.ly/CRA-PWA
