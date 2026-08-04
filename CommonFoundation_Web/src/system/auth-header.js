import { getDecryptPayload } from "../system"

export function authHeader() {
  // return authorization header with jwt token
  const payload = getDecryptPayload();

  const userToken = payload.token || "";

  if (userToken && userToken.length > 0) {
    return {
      Authorization: `Bearer ${userToken}`,
    };
  }
  return {};
}

export function authHeaderForJSReports() {
  const auth = `Basic ${btoa(
    `${process.env.REACT_APP_JS_REPORT_UNAME}:${process.env.REACT_APP_JS_REPORT_PASS}`
  )}`;
  if (auth && auth.length > 0) {
    return { Authorization: auth };
  }
  return {};
}
