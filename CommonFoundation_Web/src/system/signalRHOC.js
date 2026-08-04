import React, { useState, useEffect } from "react";
import { HubConnectionBuilder } from "@microsoft/signalr";

const buildURL = (url) => {
  let BaseUrl = window.config.serverBaseURL;

  if (BaseUrl.slice(-1) === "/") {
    BaseUrl = window.config.serverBaseURL.slice(0, -1);
  }

  return BaseUrl + url;
};

const SignalRHOC = (props) => {
  const [connection, setConnection] = useState(null);

  useEffect(() => {
    const newConnection = new HubConnectionBuilder()
      .withUrl(buildURL(props.connectionUrl), {
        accessTokenFactory: () => {
          return props.token;
        },
      })
      .withAutomaticReconnect()
      .build();

    setConnection(newConnection);
    // eslint-disable-next-line
  }, []);

  useEffect(() => {
    if (connection) {
      connection
        .start()
        .then((result) => {
          connection.on(props.connectionKey, (newData) => {
            if (newData) {
              props.updateData(newData);
            }
          });
        })
        .catch((e) => console.log("Connection failed: ", e));
    }
    // eslint-disable-next-line
  }, [connection]);

  return <div>{props.children}</div>;
};

export default SignalRHOC;
