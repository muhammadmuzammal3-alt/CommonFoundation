import React, { useState, useEffect, useCallback } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import {
  GoogleMap,
  MarkerClusterer,
  Marker,
  InfoWindow,
} from "@react-google-maps/api";
import Panel from "../Panel";
import { systemActions } from "../../../../Redux/Actions";
import { OPERATIONAL_STATUS } from "../../../../../../system";

const error = "/images/error_badge.png";
const allFine = "/images/allFine_badge.png";
const attention = "/images/attention_badge.png";
const outOfOrder = "/images/outOfOrder_badge.png";

const containerStyle = {
  height: "360px",
  width: "100%",
};

const options = {
  disableDefaultUI: true, //disable the default controls
  zoomControl: true,
};

const MapView = (props) => {
  const { t } = useTranslation("common");
  // The things we need to track in state
  const [mapRef, setMapRef] = useState(null);
  const [center, setCenter] = useState({ lat: 50.750107, lng: 22.306683 });
  const [selected, setSelected] = useState();
  const [mapRefresh, setMapRefresh] = useState(false);

  const [date, setDate] = useState(new Date());

  useEffect(() => {
    if (props.console.consoleId === props.updatedData.consoleId) {
      setDate(new Date());
    }
    //eslint-disable-next-line
  }, [props.updatedData]);

  const locations = props.console.consoleServicePoints.map((servicePoint) => ({
    servicePoint: servicePoint.servicePoint,
    servicePointId: servicePoint.servicePointId,
    operationalStatusId: servicePoint.operationalStatusId,
    code: servicePoint.code,
    description: servicePoint.description,
    location: servicePoint.location,
    lng: servicePoint.longitude ? servicePoint.longitude : 50.750107,
    lat: servicePoint.latitude ? servicePoint.latitude : 22.306683,
    lastGlobalMessageCreatedOn: servicePoint.lastGlobalMessageCreatedOn,
    lastOpenGlobalMessageCode: servicePoint.lastOpenGlobalMessageCode,
    lastOpenGlobalMessageDescription:
      servicePoint.lastOpenGlobalMessageDescription,
    lastOpenGlobalMessageAdditionalData:
      servicePoint.lastOpenGlobalMessageAdditionalData,
    width: 20,
    height: 20,
    noOfPendingMessages: servicePoint.noOfPendingMessages,
    machineImageUrl: servicePoint.machineImageUrl,
    icon:
      servicePoint.operationalStatusId === OPERATIONAL_STATUS.ALL_FINE
        ? allFine
        : servicePoint.operationalStatusId === OPERATIONAL_STATUS.ATTENTION
          ? attention
          : servicePoint.operationalStatusId === OPERATIONAL_STATUS.ERRORS
            ? error
            : servicePoint.operationalStatusId === OPERATIONAL_STATUS.OUT_OF_ORDER
              ? outOfOrder
              : "",
  }));

  const createKey = (location, index) => location.lat + location.lng + index;

  const onLoad = useCallback((map) => setMapRef(map), []);

  useEffect(() => {
    if (mapRef) {
      const bounds = new window.google.maps.LatLngBounds();
      locations.map((marker, index) => {
        bounds.extend({
          lat: marker.lat,
          lng: marker.lng,
        });
        return createKey(marker, index)
      });
      mapRef.fitBounds(bounds);
      setCenter(mapRef.getCenter().toJSON());
      if (locations.length === 1) {
        mapRef.setZoom(15)
      }
    }
    // eslint-disable-next-line
  }, [props.console, mapRefresh]);

  useEffect(() => {
    setTimeout(() => {
      setMapRefresh(true);
    }, 1000)
  }, [])

  return (
    <Panel
      minWidth="panel__google"
      date={date}
      setDate={setDate}
      console={props.console}
      currentViewType={props.currentViewType}
      setCurrentViewType={props.setCurrentViewType}
      handle={props.handle}
    >
      <div dir="ltr">
        <GoogleMap
          id="googleMap"
          mapContainerStyle={containerStyle}
          center={center}
          options={options}
          zoom={6}
          // Do stuff on map initial laod
          onLoad={onLoad}
        >
          <MarkerClusterer options={locations}>
            {(cluster) =>
              locations.map((location, index) => (
                <Marker
                  key={createKey(location, index)}
                  position={location}
                  clusterer={cluster}
                  icon={{
                    url: location.icon,
                    scaledSize: new window.google.maps.Size(
                      location.width,
                      location.height
                    ),
                    origin: new window.google.maps.Point(0, 0),
                    anchor: new window.google.maps.Point(
                      location.width / 2,
                      location.height / 2
                    ),
                  }}
                  onMouseOver={() => {
                    setSelected(location);
                  }}
                  onDblClick={() => props.setRowData(location)}
                />
              ))
            }
          </MarkerClusterer>
          {selected ? (
            <InfoWindow
              position={{ lat: selected.lat, lng: selected.lng }}
              onCloseClick={() => {
                setSelected(null);
              }}
            >
              <div>
                {
                  // eslint-disable-next-line
                  locations.map((servicePoint, index) => {
                    if (
                      servicePoint.lat === selected.lat &&
                      servicePoint.lng === selected.lng
                    ) {
                      return (
                        <table
                          className="table"
                          style={{ fontSize: "11px" }}
                          key={index}>
                          <tbody>
                            <tr>
                              <th>{t("description")}</th>
                              <td>{servicePoint.description}</td>
                            </tr>
                            <tr>
                              <th>{t("sp_code")}</th>
                              <td>{servicePoint.code}</td>
                            </tr>
                            <tr>
                              <th>{t("last_open_message")}</th>
                              <td>
                                {servicePoint.lastOpenGlobalMessageDescription}
                              </td>
                            </tr>
                            <tr>
                              <th>{t("pending_message")}</th>
                              <td>{servicePoint.noOfPendingMessages}</td>
                            </tr>
                          </tbody>
                        </table>
                      );
                    }
                  })
                }
              </div>
            </InfoWindow>
          ) : (
            ""
          )}
        </GoogleMap>
      </div>
    </Panel >
  );
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setRowData: (rowData) => dispatch(systemActions.setRowData(rowData)),
});

// mapping action and store the function via props
export default connect(null, mapDispatchToProps)(MapView);
