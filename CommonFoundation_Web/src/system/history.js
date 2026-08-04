import { createBrowserHistory } from "history";

export const history = createBrowserHistory();

export const NavigateToDefault = (
  history,
  Applications,
  currentApplicationTitle
) => {
  // eslint-disable-next-line
  Applications.map((application) => {
    if (application.title === currentApplicationTitle) {
      history.replace(application.defaultRoute.pathname, {
        name: application.defaultRoute.state.name,
      });
    }
  });
};

export const navigateToLogin = (history) => {
  history.replace("/log_in", { name: "LogIn" });
  history.go(-history)
}