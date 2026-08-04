import React, { useEffect, useState } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { Col, Container, Row, Button } from "reactstrap";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { organizationActions } from "../../../Redux/Actions";
import {
  allSharedComponents,
  addInvalidationProperty,
  removeValidationProperty,
} from "../../../../../shared";
import { toast } from "react-toastify";
import { customToast } from "../../../../../shared/utility";
import { SCREEN_ELEMENT_TYPES, setItemToStorage } from "../../../../../system";
import { CustomStyle } from "../../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";

//You can extract any shared component needed from here.
const { FormInputWrapper, CustomCheckbox } = allSharedComponents;

const GeneralTab = (props) => {
  const { t } = useTranslation("common");

  const [isValid, setIsValid] = useState(false);

  const [selectedDateFormat, setSelectedDateFormat] = useState(null);
  const [selectedOrganizationType, setSelectedOrganizationType] =
    useState(null);
  const [selectedDecimalSeparator, setSelectedDecimalSeparator] =
    useState(null);
  const [selectedThousandsSeparator, setSelectedThousandsSeparator] =
    useState(null);

  const handleSubmit = (event, values) => {
    let dataToSend;
    // check null case to submit form
    if (
      selectedOrganizationType !== null &&
      selectedDateFormat !== null &&
      selectedThousandsSeparator !== null &&
      selectedDecimalSeparator !== null &&
      isValid
    ) {
      if (selectedThousandsSeparator.id === selectedDecimalSeparator.id) {
        customToast(t("same_value_exist"), toast.TYPE.ERROR);
        return;
      }
      dataToSend = {
        ...values,
        dateFormat: selectedDateFormat,
        decimalSeparator: selectedDecimalSeparator,
        organizationType: selectedOrganizationType,
        thousandSeparator: selectedThousandsSeparator,
      };
    } else {
      return;
    }
    props.setFormState({ ...props.formState, ...dataToSend });
    props.nextTab();
  };

  useEffect(() => {
    setSelectedDateFormat(props.formState.dateFormat);
    setSelectedOrganizationType(props.formState.organizationType);
    setSelectedDecimalSeparator(props.formState.decimalSeparator);
    setSelectedThousandsSeparator(props.formState.thousandSeparator);
    setIsValid(props.formState.allowedDomains !== "" ? true : false);
  }, [props.model, props.formState]);

  const validate = (e) => {
    const newString = e.target.value;
    const allDomains =
      newString.split(";").length > 0 ? newString.split(";") : newString;
    for (let i = 0; i < newString.split(";").length; i++) {
      if (!/^@[A-Za-z0-9-]+\.[A-Za-z0-9-]+$/.test(allDomains[i].trim())) {
        document
          .getElementById("allowedDomains")
          .style.setProperty("border-color", "#dc3545", "important");
        setIsValid(false);
      } else {
        document.getElementById("allowedDomains").removeAttribute("style");
        setIsValid(true);
      }
    }
  };

  return (
    <Container>
      <Row>
        <Col>
          <AvForm
            className="form "
            id="organizationForm"
            onValidSubmit={handleSubmit}
          >
            <div className="row m-0 tab__height tabs_scrollable">
              <FormInputWrapper
                label="organizations_name"
                isRequired
                itemName="field_name"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
              >
                <AvField
                  type="text"
                  name="name"
                  maxLength="50"
                  className="input-height"
                  value={props.formState.name}
                  required
                  disabled={props.model.disabled}
                />
              </FormInputWrapper>
              <FormInputWrapper
                label="organization_types"
                isRequired
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_organizationTypeId"
              >
                <Select
                  styles={CustomStyle}
                  name="organizationTypeId"
                  options={props.organizationTypes.allOrganizationTypes}
                  value={selectedOrganizationType}
                  onChange={(e) => {
                    setSelectedOrganizationType(e);
                  }}
                  maxMenuHeight={200}
                  getOptionLabel={(x) => t(x.name)}
                  getOptionValue={(x) => x.id}
                  className="z-index4"
                  classNamePrefix=""
                  isDisabled={props.model.disabled}
                  onBlur={() =>
                    addInvalidationProperty(
                      selectedOrganizationType ? selectedOrganizationType : [],
                      0
                    )
                  }
                  onMenuOpen={() =>
                    removeValidationProperty(
                      selectedOrganizationType ? selectedOrganizationType : [],
                      0
                    )
                  }
                />
              </FormInputWrapper>
              <FormInputWrapper
                label="organizations_email"
                isRequired
                itemName="field_email"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
              >
                <AvField
                  type="email"
                  name="email"
                  className="input-height"
                  value={props.formState.email}
                  required
                  disabled={props.model.disabled}
                />
              </FormInputWrapper>
              {/* <div className="line-after-text">{"Parameters"}</div> */}
              <FormInputWrapper
                label="organizations_date_format"
                isRequired
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_dateFormatId"
              >
                <Select
                  styles={CustomStyle}
                  name="dateFormatId"
                  options={props.allDateFormats}
                  value={selectedDateFormat}
                  onChange={(e) => {
                    setSelectedDateFormat(e);
                    setItemToStorage("dateFormat", e.format);
                  }}
                  maxMenuHeight={200}
                  getOptionLabel={(x) => x.format.toUpperCase()}
                  getOptionValue={(x) => x.id}
                  className="z-index3"
                  classNamePrefix=""
                  isDisabled={props.model.disabled}
                  onBlur={() =>
                    addInvalidationProperty(
                      selectedDateFormat ? selectedDateFormat : [],
                      1
                    )
                  }
                  onMenuOpen={() =>
                    removeValidationProperty(
                      selectedDateFormat ? selectedDateFormat : [],
                      0
                    )
                  }
                />
              </FormInputWrapper>
              <FormInputWrapper
                label="organizations_thousands_separator"
                isRequired
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_thousandsSeparatorId"
              >
                <Select
                  styles={CustomStyle}
                  name="thousandsSeparatorId"
                  options={props.allThousandSeparator}
                  value={selectedThousandsSeparator}
                  onChange={(e) => {
                    setSelectedThousandsSeparator(e);
                  }}
                  maxMenuHeight={200}
                  getOptionLabel={(x) => x.name.toUpperCase()}
                  getOptionValue={(x) => x.id}
                  className="z-index2"
                  classNamePrefix=""
                  isDisabled={props.model.disabled}
                  onBlur={() =>
                    addInvalidationProperty(
                      selectedThousandsSeparator
                        ? selectedThousandsSeparator
                        : [],
                      2
                    )
                  }
                  onMenuOpen={() =>
                    removeValidationProperty(
                      selectedThousandsSeparator
                        ? selectedThousandsSeparator
                        : [],
                      0
                    )
                  }
                />
              </FormInputWrapper>
              <FormInputWrapper
                label="organizations_decimal_separator"
                isRequired
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_decimalSeparatorId"
              >
                <Select
                  styles={CustomStyle}
                  name="decimalSeparatorId"
                  options={props.allThousandSeparator}
                  value={selectedDecimalSeparator}
                  onChange={(e) => {
                    setSelectedDecimalSeparator(e);
                  }}
                  maxMenuHeight={200}
                  getOptionLabel={(x) => x.name.toUpperCase()}
                  getOptionValue={(x) => x.id}
                  className="z-index1"
                  classNamePrefix=""
                  isDisabled={props.model.disabled}
                  onBlur={() =>
                    addInvalidationProperty(
                      selectedDecimalSeparator ? selectedDecimalSeparator : [],
                      3
                    )
                  }
                  onMenuOpen={() =>
                    removeValidationProperty(
                      selectedDecimalSeparator ? selectedDecimalSeparator : [],
                      0
                    )
                  }
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="organizations_allowed_domains"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_allowed_domains"
              >
                <AvField
                  id="allowedDomains"
                  required
                  type="textarea"
                  name="allowedDomains"
                  maxLength="500"
                  value={props.formState.allowedDomains}
                  onChange={(e) => {
                    validate(e);
                  }}
                  disabled={props.model.disabled}
                  placeholder="@alphabank.gr;@unixfor.gr"
                />
              </FormInputWrapper>

              {!props.model.isActive ? (
                <FormInputWrapper
                  label="is_active"
                  itemName="field_isActive"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                >
                  <CustomCheckbox
                    id="isActive"
                    name="isActive"
                    value={props.model.isActive}
                    disabled={props.model.disabled}
                    className="custom-control custom-checkbox z-index"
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
            form="organizationForm"
            className={`icon icon--right btn btn-next btn-success btn-sm ${
              props.rtl === "rtl" ? "pull-left" : "pull-right"
            } `}
            disabled={props.model.disabled}
            onClick={() => addInvalidationProperty([], 3)}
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
  formState: state.organization.formState,
  allLocation: state.location.allLocation,
  organizationTypes: state.organizationTypes,
  allDateFormats: state.organization.allDateFormats,
  allThousandSeparator: state.organization.allThousandSeparator,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  setFormState: (data) => dispatch(organizationActions.setFormState(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(GeneralTab);
