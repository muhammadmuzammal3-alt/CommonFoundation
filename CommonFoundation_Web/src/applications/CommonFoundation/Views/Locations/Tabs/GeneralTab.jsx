import React, { useState, useEffect } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { Col, Container, Row, Button } from "reactstrap";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { locationActions } from "../../../Redux/Actions";
import { allSharedComponents } from "../../../../../shared";
import PlacesAutocomplete, {
  geocodeByAddress,
  getLatLng,
} from "react-places-autocomplete";
import Geocode from "react-geocode";

//You can extract any shared component needed from here.
const { FormInputWrapper, CustomCheckbox } = allSharedComponents;

const GeneralTab = (props) => {
  const { t } = useTranslation("common");

  const [address, setAddress] = useState("");
  const [addressComponents, setAddressComponents] = useState({
    countryName: "",
    cityName: "",
    streetName: "",
    streetNumber: "",
    postCode: "",
    countryCode: "",
  });

  const [coordinates, setCoordinates] = useState({
    latitude: null,
    longitude: null,
  });

  const handleSelect = async (value) => {
    const results = await geocodeByAddress(value);
    const latLng = await getLatLng(results[0]);
    setAddress(value);
    setCoordinates({
      latitude: latLng.lat,
      longitude: latLng.lng,
    });
  };

  const handleSubmit = (event, values) => {
    const dataToSend = {
      ...values,
      ...coordinates,
      countryCode: addressComponents.countryCode,
    };
    props.setFormState({ ...props.formState, address: { ...dataToSend } });
    props.nextTab();
  };

  useEffect(() => {
    setAddressComponents({
      countryName:
        props.formState.address.countryName !== undefined
          ? props.formState.address.countryName
          : "",
      cityName:
        props.formState.address.cityName !== undefined
          ? props.formState.address.cityName
          : "",
      streetName:
        props.formState.address.streetName !== undefined
          ? props.formState.address.streetName
          : "",
      streetNumber:
        props.formState.address.streetNumber !== undefined
          ? props.formState.address.streetNumber
          : "",
      postCode:
        props.formState.address.postCode !== undefined
          ? props.formState.address.postCode
          : "",
      countryCode:
        props.formState.address.countryCode !== undefined
          ? props.formState.address.countryCode
          : "",
    });
  }, [props.model, props.formState]);

  useEffect(() => {
    Geocode.setApiKey(process.env.REACT_APP_GOOGLE_API_KEY);
    if (coordinates.latitude !== null && coordinates.longitude !== null) {
      Geocode.fromLatLng(coordinates.latitude, coordinates.longitude).then(
        (response) => {
          let city;
          let street_number;
          let street_name;
          let country;
          let postal_code;
          let country_code;
          for (
            let i = 0;
            i < response.results[0].address_components.length;
            i += 1
          ) {
            for (
              let j = 0;
              j < response.results[0].address_components[i].types.length;
              j += 1
            ) {
              switch (response.results[0].address_components[i].types[j]) {
                case "locality":
                  city = response.results[0].address_components[i].long_name;
                  break;
                case "street_number":
                  street_number =
                    response.results[0].address_components[i].long_name;
                  break;
                case "route":
                  street_name =
                    response.results[0].address_components[i].long_name;
                  break;
                case "country":
                  country = response.results[0].address_components[i].long_name;
                  country_code =
                    response.results[0].address_components[i].short_name;
                  break;
                case "postal_code":
                  postal_code =
                    response.results[0].address_components[i].long_name;
                  break;
                case "postal_town":
                  city = response.results[0].address_components[i].long_name;
                  break;
                default:
                  break;
              }
            }
          }
          setAddressComponents({
            countryName: country,
            cityName: city,
            streetName: street_name,
            streetNumber: street_number,
            postCode: postal_code,
            countryCode: country_code,
          });
        },
        (error) => {
          console.log(error);
        }
      );
    }
  }, [coordinates]);

  return (
    <Container>
      <Row>
        <Col>
          <AvForm
            id="locationForm"
            className="form"
            onValidSubmit={handleSubmit}
          >
            <div className="tab__height row m-0 tabs_scrollable">
              {!props.model.disabled ? (
                <div className="col-md-12 col-sm-12 col-12">
                  <div className="form__form-group">
                    <span className="form__form-group-label">
                      {t("locations_address")}
                    </span>

                    <div className="form__form-group-field">
                      <div className="form__form-group-input-wrap">
                        <PlacesAutocomplete
                          value={address}
                          onChange={setAddress}
                          onSelect={handleSelect}
                        >
                          {({
                            getInputProps,
                            suggestions,
                            getSuggestionItemProps,
                            loading,
                          }) => (
                            <div key={1}>
                              <input
                                {...getInputProps({
                                  placeholder: "Search Places ...",
                                  className:
                                    "location-search-input input-height",
                                })}
                              />
                              <div className="autocomplete-dropdown-container">
                                {loading && <div>Loading...</div>}
                                {suggestions.map((suggestion, index) => {
                                  const className = suggestion.active
                                    ? "suggestion-item--active input-height font-address-search"
                                    : "suggestion-item input-height font-address-search";
                                  const style = suggestion.active
                                    ? {
                                        backgroundColor: "#fafafa",
                                        cursor: "pointer",
                                      }
                                    : {
                                        backgroundColor: "#ffffff",
                                        cursor: "pointer",
                                      };
                                  return (
                                    <div
                                      {...getSuggestionItemProps(suggestion, {
                                        className,
                                        style,
                                      })}
                                      key={index}
                                    >
                                      <span>{suggestion.description}</span>
                                    </div>
                                  );
                                })}
                              </div>
                            </div>
                          )}
                        </PlacesAutocomplete>
                      </div>
                    </div>
                  </div>
                </div>
              ) : (
                ""
              )}
              <FormInputWrapper isRequired label="locations_country">
                <AvField
                  required
                  type="text"
                  name="countryName"
                  disabled={props.model.disabled}
                  value={
                    addressComponents.countryName !== undefined
                      ? addressComponents.countryName
                      : ""
                  }
                />
              </FormInputWrapper>
              <FormInputWrapper isRequired label="locations_city">
                <AvField
                  required
                  type="text"
                  name="cityName"
                  disabled={props.model.disabled}
                  value={
                    addressComponents.cityName !== undefined
                      ? addressComponents.cityName
                      : ""
                  }
                />
              </FormInputWrapper>
              <FormInputWrapper isRequired label="locations_city_name">
                <AvField
                  required
                  type="text"
                  name="streetName"
                  disabled={props.model.disabled}
                  value={
                    addressComponents.streetName !== undefined
                      ? addressComponents.streetName
                      : ""
                  }
                />
              </FormInputWrapper>
              <FormInputWrapper isRequired label="locations_street_number">
                <AvField
                  required
                  type="text"
                  name="streetNumber"
                  disabled={props.model.disabled}
                  value={
                    addressComponents.streetNumber !== undefined
                      ? addressComponents.streetNumber
                      : ""
                  }
                />
              </FormInputWrapper>
              <FormInputWrapper label="locations_state_province_region">
                <AvField
                  type="text"
                  name="stateProvinceRegion"
                  disabled={props.model.disabled}
                  value={props.formState.address.stateProvinceRegion}
                />
              </FormInputWrapper>
              <FormInputWrapper label="locations_post_code">
                <AvField
                  type="text"
                  name="postCode"
                  disabled={props.model.disabled}
                  value={
                    addressComponents.postCode !== undefined
                      ? addressComponents.postCode
                      : ""
                  }
                />
              </FormInputWrapper>
              {!props.model.isActive ? (
                <FormInputWrapper label="is_active">
                  <CustomCheckbox
                    className="custom-control custom-checkbox z-index"
                    name="isActive"
                    id="isActive"
                    value={props.model.isActive}
                    disabled={props.model.disabled}
                  />
                </FormInputWrapper>
              ) : (
                ""
              )}
            </div>
          </AvForm>
          <hr />
          <Button
            type="submit"
            color="success"
            form="locationForm"
            className={`icon icon--right btn btn-next btn-success btn-sm ${
              props.rtl === "rtl" ? "pull-left" : "pull-right"
            } `}
            disabled={props.model.disabled}
          >
            <p>
              {t("next")} <ChevronRightIcon />
            </p>
          </Button>
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  rtl: state.rtl.direction,
  formState: state.location.formState,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setFormState: (data) => dispatch(locationActions.setFormState(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(GeneralTab);
